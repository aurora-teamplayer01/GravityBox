#!/usr/bin/env python3
"""Offline design model only. Run with python3 balance.py. No Unity profile I/O."""
import json
from bisect import bisect_right
from pathlib import Path

HERE = Path(__file__).resolve().parent
FIRST = [3, 6, 15, 21, 27, 33, 39, 45, 54, 66,
         78, 90, 105, 123, 144, 168, 195, 225, 261, 303,
         351, 405, 468, 540, 624, 720, 831, 957, 1101, 1269]
REPLAY = [x // 3 for x in FIRST]
LEVELS = [1, 3, 3, 6, 11, 17, 25, 34, 49, 70, 86]
UNITS = [0, 1, 5, 12, 24, 46, 78, 122, 181, 260, 358]
DAYS = [1, 1, 1, 2, 3, 5, 8, 12, 17, 23, 30]


def floor_xp(level):
    if level <= 3:
        return (0, 10, 30)[level - 1]
    if level > 86:
        n = min(10, level - 86)
        return floor_xp(86) + 120 * n * (n + 1) + 2400 * max(0, level - 96)
    steps = min(level - 3, 10)
    return 30 + steps * (40 + 10 * (steps - 1)) + 240 * max(0, level - 13)


FLOORS = [floor_xp(i) for i in range(1, 97)]
GATES = [floor_xp(n) for n in LEVELS]
GATES[2] = 50


def level_of(xp):
    if xp >= FLOORS[-1]:
        return 96 + (xp - FLOORS[-1]) // 2400
    return bisect_right(FLOORS, xp)


def old_floor(level):
    return (0, 10, 30)[level - 1] if level <= 3 else 30 + 40 * (level - 3)


def old_level(xp):
    return 1 if xp < 10 else 2 if xp < 30 else 3 + (xp - 30) // 40


def migrate_v14(xp):
    """Keep the old level and at least its fraction of the XP bar."""
    lv = old_level(xp)
    lo, hi = floor_xp(lv), floor_xp(lv + 1)
    width = old_floor(lv + 1) - old_floor(lv)
    return lo + ((xp - old_floor(lv)) * (hi - lo) + width - 1) // width


def award(room, clears, *, won=True, paid=False, practice=False):
    if not won or paid or practice:
        return 0
    return (REPLAY if clears else FIRST)[room - 1]


def room_gate(room):
    for end, stage, total in ((3, 0, 0), (4, 1, 0), (5, 2, 15), (7, 2, 25),
                              (15, 2, 30), (20, 3, 50), (25, 4, 120), (30, 5, 230)):
        if room <= end:
            return stage, total
    raise ValueError(room)


def train(stats, skill, units):
    for _ in range(units):
        other = min((i for i in range(4) if i != skill), key=stats.__getitem__)
        stats[skill] += 4
        stats[other] += 1


def simulate(turns, specialist=False, highest=False, care=0, lost=False):
    """One session/day from the end of E2. Calendar and stamina are budgets, not wall-clock ticks."""
    stage, units, fresh, campaign = 2, 5, 0, False
    stats = [1, 2, 1, 1]
    train(stats, 0, 4)  # Three E1 drills (2, 1, 1).
    drops, gems = 10, 0
    campaign_xp, other_xp = sum(FIRST[:4]), 6
    room, cursor, drills, c30, repeats, missed = 4, 0, 0, None, 0, 0
    days = [1, 1, 1]
    for day in range(1, 366):
        energy = 60 if day == 1 else 75
        sun = True
        trained = 0
        if day > 1:
            other_xp += care
        for slot in range(turns):
            if sun and energy < 60:
                energy += 30
                sun = False
            g = stage + 1
            fee = UNITS[g] - UNITS[stage]
            if (day >= DAYS[g] and energy >= 60 and campaign and
                    campaign_xp + other_xp >= GATES[g] and
                    units >= UNITS[g] and min(stats) >= UNITS[g] // 4 and
                    fresh >= fee and gems >= fee and drops >= fee * 3):
                stage, fresh, campaign = g, 0, False
                days.append(day)
                drops -= fee * 3
                gems -= fee
                if g == 10:
                    return dict(turns=turns, specialist=specialist, highest=highest,
                                daily_care_xp=care, days=days, c30_day=c30, missed=missed,
                                replay_wins=repeats, campaign_xp=campaign_xp, other_xp=other_xp,
                                xp=campaign_xp + other_xp, level=level_of(campaign_xp + other_xp))
            assert energy >= 6
            energy -= 6
            if slot % 2:
                n = 1 if trained else 3
                train(stats, 0 if specialist else drills % 4, n)
                drills += 1
                trained += 1
                units += n
                fresh += n
                drops += n * 5
                gems += n
                other_xp += 2 if trained <= 4 else 0
                assert sum(stats) == units * 5
                continue
            # Drop one opportunity every third day, even if energy was spent.
            if lost and day % 3 == 0 and slot == 0:
                missed += 1
                continue
            required, total = room_gate(min(room + 1, 30))
            if room < 30 and stage >= required and sum(stats) >= total:
                room += 1
                campaign_xp += award(room, 0)
                if room == 30:
                    c30 = day
            else:
                count = (room // 10) * 10 if room >= 10 else room
                campaign_xp += award(room if highest else cursor + 1, 1)
                cursor = (cursor + 7) % count
                repeats += 1
            campaign = True
    raise AssertionError('Unreachable E10')


def checks():
    assert len(FIRST) == 30 and sum(FIRST) == 9267
    assert sum(FIRST[:3]) == 24 and sum(FIRST[:4]) + 6 == 51
    assert all(b * 100 >= a * 115 for a, b in zip(FIRST, FIRST[1:]))
    for r, xp in enumerate(FIRST, 1):
        assert award(r, 0) == xp and award(r, 1) * 3 == xp == award(r, 999) * 3
        assert award(r, 0, paid=True) == award(r, 0, practice=True) == award(r, 1, won=False) == 0
    for count in (10, 20, 30):
        assert len({7 * k % count for k in range(count)}) == count
    assert [level_of(x) for x in FLOORS] == list(range(1, 97))
    assert [level_of(x - 1) for x in FLOORS[1:]] == list(range(1, 96))
    assert GATES[-1] == 18850 and level_of(30) == 3 and level_of(51) == 3
    for xp in range(0, 50001, 2):
        new = migrate_v14(xp)
        assert old_level(xp) == level_of(new) and new >= xp
    assert level_of(migrate_v14(2147483646)) == old_level(2147483646)
    # Existing guided players retain every previously paid +8.
    guided = [migrate_v14(8 * done) + sum(FIRST[done:3]) + 6 for done in range(4)]
    assert guided == [30, 35, 37, 30] and all(x + FIRST[3] >= 50 for x in guided)
    assert all(migrate_v14(xp) + 30 - xp == 30 for xp in (24, 26, 28, 30))
    return guided


def data():
    guided = checks()
    schedules = [simulate(t, spec, high) for t in (2, 4, 8)
                 for spec in (False, True) for high in (False, True)]
    schedules.extend([simulate(4, care=8), simulate(4, lost=True)])
    assert all(s['c30_day'] and s['days'][9] < s['days'][10] for s in schedules)
    assert all(60 <= s['days'][9] <= 90 for s in schedules if s['turns'] == 4)
    return dict(first=FIRST, replay=REPLAY, level_floor_1_to_86=FLOORS[:86],
                level_floor_87_to_96=FLOORS[86:], xp_per_level_after_96=2400,
                evolution_xp_0_to_10=GATES,
                guided_v14_after_care=guided, schedules=schedules)


def fmt(n):
    return f"{n:,}".replace(",", ".")


def report(results):
    rows = []
    cumulative = 0
    for i, (x, y) in enumerate(zip(FIRST, REPLAY), 1):
        cumulative += x
        inc = "—" if i == 1 else f"{100 * (x / FIRST[i - 2] - 1):.1f}%".replace(".", ",")
        rows.append(f"| C{i:02d} | {fmt(x)} | {inc} | {fmt(y)} | {fmt(cumulative)} | {level_of(cumulative)} |")
    timeline = []
    for case in results["schedules"]:
        if case["specialist"]:
            continue
        mode = "Phòng cao nhất" if case["highest"] else "Xoay vòng"
        if case["daily_care_xp"]:
            mode = "Xoay vòng, +8 chăm"
        if case["missed"]:
            mode = "Xoay vòng, bỏ lượt"
        days = [case["days"][i] for i in (3, 6, 9, 10)]
        values = [case["turns"], mode, case["c30_day"], *days, fmt(case["xp"]), case["level"]]
        timeline.append("| " + " | ".join(map(str, values)) + " |")
    guided = [f"| {i} | {8*i} | {sum(FIRST[i:3])} | {xp} | {xp+FIRST[3]} |"
              for i, xp in enumerate(results["guided_v14_after_care"])]
    base = results["schedules"][4]
    farm = results["schedules"][5]
    return f"""# Kinh nghiệm Campaign · C01–C30

**Mỗi lần thắng lại nhận đúng một phần ba XP của lần thắng đầu tại chính phòng đó.** Người chơi chọn phòng nào cũng được. Màn đề xuất chỉ giúp tìm bài để ôn. Booster, số lần thử trong một lượt, số sao, ngày nuôi và việc có xem quảng cáo đều không thay đổi XP.

Bảng giá và thang cấp đã được tích hợp vào mô hình C# của Pet Life. [Mô phỏng độc lập](balance.py) sinh tài liệu này và [bảng số liệu](economy.json). Kết quả kiểm tra cuối trang chạy bằng Mono trên hồ sơ thử tạm thời. Đối chiếu với [mô hình hiện hành](../../../../Studies/PetLife/Assets/Model/PetLifeModel.cs), [trạng thái](../../../../Studies/PetLife/Assets/Model/PetState.cs), [save v15](../../../../Studies/PetLife/Assets/Model/PetArchive.cs) và [kịch bản kiểm thử](../../../../Tools/Tests/PetCampaign.cs).

## Cách trao thưởng

- Chụp số lần đã thắng trước khi ghi kết quả. Lần đầu dùng `first[room-1]`. Từ lần kế tiếp dùng `replay[room-1]`, kể cả ôn cơ bản giữ nguyên rank hoặc chọn liên tiếp cùng phòng. Mảng dùng thứ tự C01–C30, khi nạp save phải tra ID bền vững.
- Vẫn cho **+3 Drops** nếu nhặt đủ ba sao. Giữ riêng thưởng này và bộ quà kết thúc chăm đầu tiên. Campaign không tự tăng bốn chỉ số luyện tập. Điều kiện mở màn và chi phí chơi lại giữ nguyên.
- Bỏ điều kiện thưởng theo đồng hồ, phòng luân phiên, lần ôn trước và nhánh +8/+20. Khi muốn gợi ý phòng ôn, nhảy bảy vị trí trong 10, 20 hoặc 30 phòng đã hoàn thành trọn chương. Bước ba cũ bỏ sót 20 phòng trong vòng 30. Người chơi luôn có quyền chọn một phòng đã qua khác.
- Chỉ trả một lần sau khi thắng và lưu thành công. Khoá giao dịch là ID của lượt đã trả năng lượng. Thua, bỏ, luyện thử, nhấn nhận hai lần hoặc khôi phục một lượt đã nhận đều cộng 0. Thử lại trong cùng lượt không tạo lượt thắng mới. Tách phần thưởng của ba phòng hướng dẫn khỏi lượt thường nhưng cùng gọi bảng giá.
- Hiển thị ngay ở thẻ phòng và trên phiếu thắng. Chẳng hạn C30 ghi **+1.269 XP** lần đầu, sau đó **Replay · +423 XP**. Thanh XP chạy qua từng ngưỡng thực tế vì một lượt có thể vượt nhiều cấp. Đừng chỉ dùng cấp cuối và cấp trước nó để vẽ.

## Bảng trả thưởng

Tăng ít nhất 15% sau mỗi phòng, mọi số đều chia hết cho ba. C01–10 cộng {fmt(sum(FIRST[:10]))}, C11–20 cộng {fmt(sum(FIRST[10:20]))}, C21–30 cộng {fmt(sum(FIRST[20:]))} XP. Hai cột cuối chỉ tính mỗi phòng thắng một lần, chưa tính chăm và tập.

| Phòng | Lần đầu | Tăng | Mỗi lần lại | Cộng dồn | Lv |
|---|---:|---:|---:|---:|---:|
{chr(10).join(rows)}

## Thang cấp và nhịp mở màn

Nếu cứ thêm 40 XP mỗi cấp sau Lv3, {fmt(cumulative)} XP đã đưa pet lên **Lv{old_level(cumulative)}**. Phương án dưới đây đưa pet tới **Lv{level_of(cumulative)}** sau cùng số XP. Tốc độ lột xác vẫn phụ thuộc số bài tập, ngày nuôi, điều kiện chăm sóc và tài nguyên của từng giai đoạn.

- Giữ Lv1, Lv2, Lv3 tại 0, 10, 30 XP. C02 kết thúc ở 9 XP, C03 lên Lv2. Ba hành động chăm tiếp theo đưa pet tới Lv3. Hướng dẫn vẫn chặn mở tính năng sớm.
- Từ Lv3, lên thêm một cấp tốn 40, 60, 80… tới 240 XP ở Lv13 → Lv14. Giữ 240 tới Lv86. Từ Lv86 → Lv87 tốn 240, sau đó mỗi bậc tăng thêm 240 cho tới 2.400 rồi giữ nguyên. Áp dụng cùng công thức cho thanh cấp, mở đồ chơi, thời gian ngủ, điều kiện tiến hoá và save.
- C21–25 yêu cầu đã qua phòng trước, E4 và tổng chỉ số 120. C26–30 tương ứng E5 và 230. Hai tổng này đã nằm trong điều kiện E4/E5 chuẩn. Không chồng thêm khoá theo ngày. Nếu phòng kế đang khóa, ưu tiên đúng hoạt động còn thiếu. Cho ôn phòng đã qua khi cần thêm XP.
- Giữ một trận Campaign thắng trong mỗi giai đoạn từ E2, C04 bắt buộc từ E1. Tiếp tục áp dụng đủ bốn chỉ số chăm từ 60, tối thiểu từng môn, số đơn vị tập mới, Drops và tinh thạch. Mốc XP không tự cấp quyền tiến hoá.

| Đích | Lv tối thiểu | XP tối thiểu | Ngày nuôi tối thiểu | Đơn vị tập mới |
|---|---:|---:|---:|---:|
{chr(10).join(f'| E{i} | {LEVELS[i]} | {fmt(GATES[i])} | {DAYS[i]} | {UNITS[i]-UNITS[i-1]} |' for i in range(1, 11))}

**Ngân sách thời gian đề xuất, chưa đo bằng người chơi.** Intro 30 giây, ba phòng mỗi phòng 40, chăm 90, chuyển màn 15, ủ E1 15 và biến hình 15 đưa E1 tới phút 4 giây 45. Tiếp theo C04 60 giây, ba lượt tập mỗi lượt 45, chuyển màn 30, ủ E2 30 và biến hình 15 đưa E2 tới phút 9 giây 15. Dư 45 giây cho một lần thử lại trước mốc 10 phút. Chưa cộng thời gian quảng cáo hoặc các thao tác nghỉ. Đây là mục tiêu thời lượng của tuyến nhanh. Kịch bản C# có thêm thời gian thử đồ chơi và phơi nắng đạt E2 sau 11 phút 44 giây. Cần đo lại với người chơi. Các mốc ủ lấy từ [kế hoạch kiếm tiền](../../../../PLANS/pet-life/campaign-ads/PLAN.md).

## Mô phỏng nhịp chơi

Bảng ghi **ngày đạt mốc**. Cột XP và Lv chốt ngay khi đạt E10. Ngày 1 chơi hết hướng dẫn tới E2 rồi tiếp tục lịch. Các lượt trong bảng là lượt thêm sau hướng dẫn.

| Lượt/ngày | Chọn khi phải ôn | C30 | E3 | E6 | E9 | E10 | Tổng XP | Lv |
|---:|---|---:|---:|---:|---:|---:|---:|---:|
{chr(10).join(timeline)}

**Điểm đáng chú ý.** Với 4 lượt/ngày, người chơi có thể qua C30 ngày {base['c30_day']} rồi còn {base['days'][10]-base['c30_day']} ngày trước E10. Đây là rủi ro lặp nội dung. Nên có biến thể tự chọn sau C30 như thử thách không dùng booster, thu đủ sao hoặc đổi đường qua phòng. Giữ nguyên điều khiển và XP ôn. Đừng lấy việc quay lại cùng phòng làm điều kiện xem quảng cáo.

Chơi lại phòng cao nhất ở cùng nhịp tăng tổng XP từ {fmt(base['xp'])} lên {fmt(farm['xp'])}. Cả hai vẫn cần tới ngày {farm['days'][10]} để đủ đơn vị luyện. Nếu chỉ tăng 240 XP/cấp mãi, trường hợp cực đoan này đạt Lv{86+(farm['xp']-GATES[-1])//240}. Đoạn giãn sau Lv86 đưa về Lv{farm['level']}. Người chơi vẫn có thể mở đồ sớm và chạm mức ngủ một giờ sớm hơn. Chỉ riêng {((GATES[-1]-cumulative)+REPLAY[-1]-1)//REPLAY[-1]} lượt ôn C30 sau khi hoàn thành 30 phòng đã đủ phần XP của E10. Cần theo dõi số ngày chơi cùng một phòng, tỷ lệ bỏ khi chờ ngủ và tỉ lệ đến E6 sau C30.

### Giới hạn phép tính

- Giả định C01–03 nhận 24 XP, ăn, tắm và chơi cộng 6, C04 cộng 21. Khởi đầu E2 với 51 XP, 5 đơn vị tập tích luỹ, 10 Drops và 0 tinh thạch. Không tính thưởng sao, quảng cáo, mua vật phẩm hoặc lượt thử trả phí.
- Xen kẽ một lượt Campaign và một lượt tập. Ưu tiên phòng mới. Khi bị chặn hoặc hết nội dung, thử hai cách ôn như bảng. Lượt tập đầu sau E2 mỗi 24 giờ cho 3 đơn vị, các lượt sau cho 1. Mỗi đơn vị cho 4 điểm môn chính, 1 điểm môn yếu khác, 5 Drops và 1 tinh thạch. Giữ +2 XP/lượt tập tối đa 4 lần/ngày. Mỗi lần tiến hoá chi 3 Drops và 1 tinh thạch cho mỗi đơn vị yêu cầu mới.
- Xét tiến hoá trước từng lượt. Một phiên mỗi 24 giờ, một lần ngủ giữa hai phiên. Giả định người chơi tự chăm đủ no, sạch và vui. Năng lượng đầu E2 là 60, từ ngày sau dùng mức bảo thủ 75, mỗi lượt mất 6, phơi nắng thêm 30 đúng một lần nếu xuống dưới 60. Lịch thường bỏ qua toàn bộ XP chăm sau mở đầu để kiểm tra biên thấp. Biến thể +8 giả định từ ngày 2 có bốn lần chăm đạt thưởng. Kịch bản bỏ lượt mất cơ hội Campaign đầu mỗi ngày thứ ba và vẫn tính chi phí năng lượng.
- Có 14 kịch bản, gồm cả luân phiên môn và chuyên Sức mạnh. Các cặp này trùng ngày tiến hoá trong mô hình. Tệp JSON giữ đủ kết quả. Đây là mô hình ngân sách theo ngày, chưa tái hiện đồng hồ từng giây, chờ ủ thực tế, kỹ năng thao tác, vật lý, cơ chế hồi phục sau vắng quá 72 giờ hay xác suất thắng. Không suy ra tỷ lệ giữ chân từ bảng.

## Chuyển hồ sơ v14 sang v15

1. v15 hỗ trợ XP lẻ, dùng trường XP 64 bit và lưu thêm một byte booster trước danh mục phòng. Kiểm tra luật XP chẵn khi đọc v14 trước khi đổi. Không áp dụng kiểm tra chẵn cho định dạng mới vì ngay C01 đã được 3. Đọc cả hai slot theo định dạng gốc, chọn bản hợp lệ có số phiên bản ghi mới nhất. Chỉ chuyển một lần rồi lưu sang slot còn lại.
2. Bảo toàn Lv cũ và phần trăm thanh XP. Lấy phần tiến độ giữa hai ngưỡng cũ, nhân với độ rộng cấp mới, làm tròn lên rồi thêm ngưỡng đầu cấp mới. Ví dụ Lv86 cũ 3.350 XP sang Lv86 mới 18.850 XP. Không trả bù các phòng đã qua. Giữ các điều kiện ngoại lệ cho người đang đi theo thang cũ.
3. Giữ ID C01–20, cấp thử thách, lượt đã thanh toán, checkpoint, ký sinh, trạng thái thua, sao, ví, màu và album. C21–30 khởi tạo chưa qua, 0 sao. 30 cờ truy cập và 60 bit sao vẫn vừa vùng đang có. Không xoay lại ID của các bài tập. Lượt dở tiếp tục trên vé cũ, tra bảng khi nhận, không thu năng lượng lần hai. Lượt đã nhận trước nâng cấp không trả lại.
4. Hướng dẫn v14 đã cộng 8 XP cho mỗi phòng xong. Giữ phần đã nhận rồi dùng giá mới cho các phòng còn lại. Người đang ở bước ăn, tắm hoặc chơi tiếp tục từ 24, 26 hoặc 28 XP. Không gọi lại hành động hoặc cấp lại quà đã nhận. Trường hợp lên Lv3 trước khi chăm xong vẫn phải hoàn thành hướng dẫn.

| Số phòng đã qua | XP cũ | XP phòng còn lại tới C03 | Sau chăm | Sau C04 |
|---:|---:|---:|---:|---:|
{chr(10).join(guided)}

## Kiểm thử

Chạy `python3 balance.py` tại thư mục này. Mã kiểm tra 30 giá trị và mức tăng, chia ba chính xác, ôn nhiều lần, các trường hợp không thưởng, hết vòng 10/20/30, biên 96 cấp, bốn điểm dừng hướng dẫn, các bước chăm, 25.001 giá trị XP chẵn v14 từ 0 tới 50.000 và một điểm sát giới hạn 32 bit. Mô phỏng kiểm tra tới được C30 và E10 trong cả 14 lịch.

### Đối chiếu mô hình C# đã tích hợp

Đã chạy các script dưới đây từ thư mục gốc bằng `sh Tools/Tests/<tên>.sh`. Đây là kết quả ghi nhận khi tích hợp v15. Chạy riêng Python chỉ tái tạo mô phỏng và tài liệu.

| Bộ kiểm tra | Kết quả |
|---|---|
| [PetCampaign](../../../../Tools/Tests/PetCampaign.cs) | 13.284 kiểm tra đạt. Đi đủ C21–30 bằng tín hiệu thắng, ôn 30 phòng, C30 lại nhận 423 XP kể cả giữ hạng. Khôi phục booster và chốt 42, Retry xoá hiệu lực, giữ năng lượng đã trừ. Kiểm tra bảy bước hướng dẫn v14, vé dở và vé chờ nhận, điểm sát giới hạn Int32, slot hỏng và lỗi ghi. |
| [PetLife](../../../../Tools/Tests/PetLife.cs) | 211.163 kiểm tra đạt. Kịch bản mở đầu cộng thêm thời gian chơi đồ và phơi nắng cho E1 ở giây 300 và E2 ở giây 704. Mô hình đạt E9/E10 vào ngày 65/90 khi đi đều, 86/119 khi trượt một trong bốn lượt. |
| [PetGlassIntro](../../../../Tools/Tests/PetGlassIntro.cs) | 9.258 kiểm tra đạt, gồm hồ sơ ở bốn nhóm tuổi, chơi C04 hai lần, mở lại khi dở và vắng bảy ngày. |
| PetDays, PetCareHistory, PetInk | Lần lượt 693, 403 và 393 kiểm tra đạt. Bao phủ lịch ngủ, lịch sử chăm, trạng thái màu và album. |
| [PetTrainingEconomy](../../../../Tools/Tests/PetTrainingEconomy.cs) | Đạt 15 lịch, gồm đối chứng không ngủ. Kiểm tra thêm với `--session` cho 15 lượt sau E2 và 21 lượt khi đã nghỉ đầy. |
| PetGestures | Đạt 1.512 lượt giải bài tập ở 15/30/60/120 Hz và kiểm tra tương tác đồ chơi. |

**Mốc đối chiếu khi ngủ mỗi tối.** Mô hình C# của PetTrainingEconomy chia hai phiên mỗi ngày, có trừ năng lượng, cộng XP chăm thực tế theo luật và tính một phần lượt mở đầu vào ngày 1. Với 2, 4 và 8 lượt/ngày, E9/E10 lần lượt ở ngày 92/125, 66/91 và 43/60. Sai khác nhỏ với lịch Python đến từ cách chia phiên và điều kiện chăm.

Các thử nghiệm dùng hồ sơ tạm và sự kiện thắng do bộ kiểm thử gửi. Chúng không thay thế việc giải phòng bằng vật lý, kiểm tra giao diện trên máy hay đo thời gian chơi thực.
"""


if __name__ == "__main__":
    if not __debug__:
        raise SystemExit("Run without -O to enable the checks.")
    results = data()
    markdown = report(results)
    (HERE / "economy.json").write_text(json.dumps(results, indent=2) + "\n", encoding="utf-8")
    (HERE / "BALANCE.md").write_text(markdown, encoding="utf-8")
    print(f"{len(FIRST)} rooms, {sum(FIRST)} first-clear XP, {len(results['schedules'])} schedules. Checks passed.")
