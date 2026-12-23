# C24 · Hai bản in / Overprint

[Toàn chương](../README.md) · [Duyệt từng pha](../review.html#C24) · [Nguyên tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../../ArtDirection/COghe/STYLE_RULES.md)

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế PF1 · 22/12/2026 · Codex**. Pet Life 1.8, nguồn `22b69d59`. ID `coghe.pet.c24`, save 24, cảnh `COgheSlimeS124.unity`, `Room24.asset`. Dựng bằng `LifeBuild` và `TankLayout` mở rộng. [Khung đã có](../../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md), [dữ liệu đề xuất](../rooms.json).

| Thiết kế | Prototype | Hoàn thiện | Nghiệm thu |
|---|---|---|---|
| Sơ đồ PF1 | [Unity](../MECHANISMS.md) | Đã thử vật lý trên Mac | [Đường giải và giới hạn](../../../../Verification/COghePetLife/Foundry/README.md) |

**Trợ lực hiện hành** · Tăng lực bật, khiên và mốc quay lại. Xem [vị trí nhặt](../EARLY.md) và [kiểm tra trong game](../../../../Verification/COghePetLife/Boosters/README.md). Các trợ lực trên sơ đồ PF1 thuộc phương án cũ.

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

**Trí nhớ** · Chọn đúng lúc đổi hình. In sớm sẽ mất dấu vừa lấy, nhưng luôn có máy in lại ngay bên cạnh. Sau C23, cần E4 với tổng tối thiểu 120 đã nằm trong tiến hoá. Giữ điều kiện sức khoẻ chung Pet Life. Qua cửa chương rồi thì lực cơ bản phải đủ. Không cần mua, xem quảng cáo, chuyên một môn hoặc nhặt booster. Sau hai lần hụt cùng chỗ chỉ cho nháy cặp cơ quan liên quan, không vẽ sẵn quỹ đạo. Chỉ ghi hành động đã chạm, không ghi là đã hiểu vì thấy gợi ý.

## 3. Phác thảo, hình học, camera và thao tác

**[Bản chơi · 22/12/2026](../TIDES.md)** · Khung 6436 × 2810 mm, gốc dưới trái. Tâm thân ban đầu (5680, 172), cửa (5946, 2810). Bốn cú bật cuối giữa các bệ giữ nguyên cao độ và dùng lực thường.

| Chốt · mã | Tâm bệ (mm) | Cách bệ trước theo chiều ngang (mm) |
|---|---:|---:|
| P26 · b5 | 4095, 1730 | – |
| P27 · c5 | 4541, 1740 | 446 |
| P28 · d6 | 5007, 1940 | 466 |
| P29 · e7 | 5493, 2170 | 486 |
| P30 · f8 | 5999, 2390 | 506 |

**Hồ sơ PF1 gốc** · Hình và các phần bên dưới lưu phương án ban đầu. Xem [cơ quan đang dùng](../MECHANISMS.md) và [bố trí cuối phòng](../TIDES.md) khi kiểm tra bản chơi.

![Sơ đồ đường bật và điểm hồi C24](route.svg)

Rộng 5710 × cao 2920 mm. Gốc đáy trái · xuất phát f0 · (5480, 220) · lấy trợ lực 92 · (3380, 840) · tâm lỗ (5480, 2920). Vòng đứt xanh là điểm nghỉ, hình thoi có dấu cộng là cơ hội nhặt, sao vàng là mục tiêu phụ. Nét liền chỉ thứ tự điểm đáp, nét đứt tím là đường rẽ. Sơ đồ mô tả ý định bố trí, không mô phỏng quỹ đạo.

- Cung mẫu chia bốn pha · `f0 e1 d1 c2 b2 a1 92 83 → nghỉ → 73 63 52 42 32 21 11 02 → nghỉ → 13 24 35 45 55 65 76 86 → nghỉ → 96 a6 b5 c5 d6 e7 f8`. Các mã là vị trí trên lưới, tra mm tại [bảng tâm](../rooms.json). Dấu sao theo thứ tự `b2 11 d6`, hai điểm cách bằng / dùng chung một ID.
- Camera chính diện nhìn trước một bệ, khóa khi ngắm, theo cả hai trục sau nhả. Hộp khóa xoay. Khi bám, đặt ngón trên vùng chơi → kéo ngược → nhả ở bất cứ đâu để bật. Không chạm nút trên bản đồ, không đổi điều khiển giữa chừng. Không có chế độ chọn mặt, ống riêng hay phân thân.
- Mục tiêu dựng xám gồm bệ nghỉ rộng ≥ 300 mm, khoảng đổi hướng ≥ 320 mm, khe thường ≥ 220 mm, thử lại theo bao thân thật. Kính trần vẫn bám, chỉ mép phủ tím trượt đúng `SlipRegions`. Giữ vận tốc gốc ở 100%. Xem [đặc tả chung](../README.md) cho UI, dung sai và hướng camera.

## 4. Lời giải, kết thúc và phục hồi

| Pha | Thao tác | Điều kiện và kết quả | Tín hiệu thật | Hụt |
|---|---|---|---|---|
| 1 · Đĩa trước | Chạm khuôn đĩa, lăn vào ổ tròn rồi gặp lại bàn in đã trượt sang bên và đổi sang nêm. | G0 → G1 khi đủ `d1 a1` | Đĩa lún sâu và mặt bàn chuyển từ tròn sang tam giác. | Hứng về đầu |
| 2 · Kê sàn | Qua chổi đầu, ghim nêm vào chân sàn rồi đi qua góc trái. | G1 → G2 khi đủ `83 42 21` | Bệ trên hạ bàn in thứ hai vào đúng tầm bật, chổi chuyển sang ngủ. | Giữ 83 |
| 3 · Chìa sau | In chìa trên bệ vừa hạ, chọn nhịp chổi thứ hai, mở ổ. | G2 → G3 khi đủ `24 65` | Ba huy hiệu trên mạch lần lượt sáng, không hiện ba dấu trên thân. | Giữ 02 |
| 4 · Lật lối ra | Đi theo ray lên, đạp chốt thấp và bật ngược lên mái phía phải. | G3 → G4 khi đủ `96 c5` | Tấm trần trượt ngang tránh trục bay. | Giữ 86 |

Đọc nhóm chốt từ trái sang phải, **/** là hai cách độc lập. Chốt đã tác động có thể được ghi trước lúc đến mốc nghỉ. Số bệ trên hình không đồng nghĩa với số công tắc.

Một tuyến qua các chốt. Thử đủ cả nhịp chờ an toàn lẫn đi liên tục. Có thể đổi điểm đáp trên kính giữa các chốt.

**Nhựa giữ dấu ở 92**, tác dụng gần 63. Lần đầu chạm chổi rửa, vỏ trong suốt bong ra thay cho dấu. Không giữ hai hình cùng lúc. **Bỏ qua viên** · Chờ chổi lùi vào hộp. Nếu bị quét, nhận lại ở máy cạnh chổi, không cần mất mạng.

**Phục hồi** · Hai hộc in lại ở 73 và 35 chỉ trả dấu đúng pha. Chổi làm mất dấu, không mất chốt và không đẩy thân vào góc. Điểm nghỉ sau ba pha tại 83 · (3030, 1150) → 02 · (230, 840) → 86 · (3030, 2080). Không có pha ngạt hoặc cắn. Không chia cơ thể. Chỉ nhận thắng khi thân đã tụ trong phòng và đủ 32 hạt đi qua FinalExit sau cả bốn pha. Lối chuyển trong phòng không trả thưởng. Retry về đầu vé, hủy lực và lệnh cũ. Khôi phục app đang chơi tại mốc nghỉ gần nhất.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

| ID cục bộ · tâm mm | Bộ phận | Tham số thử, chuyển trạng thái và hiệu ứng |
|---|---|---|
| d1 · (4780, 530) | Khuôn đĩa | Đế 240 mm in đĩa, giữ điểm ngắm trên thân. Trạm I đổi mặt sau khi mở ổ tròn và thả nêm ở 83. |
| a1 · (3730, 530) | Ổ tròn | Khớp đĩa trong họng 220 mm. Vành thụt xuống 22 mm. |
| 83 · (3030, 1150) | Khuôn nêm | Đế 240 mm in nêm. Một góc nhô ra đánh dấu mặt tì. Trạm I đổi mặt sau khi mở ổ tròn và thả nêm ở 83. |
| 63 · (2330, 1150) | Chổi rửa | Quét 160 mm trong 1,0 s, rút 0,5 s, nghỉ 2 s. Chỉ gỡ dấu một lần mỗi lần vào. |
| 42 · (1630, 840) | Rãnh | Rãnh 220 mm nhận nêm hoặc kiện đúng ID theo mạch. Đẩy chốt 32 mm. |
| 21 · (930, 530) | Bàn nâng | Bệ rộng 260 mm, hành trình 240 mm trong 0,9 s, gọi lại từ hai bờ. |
| 24 · (930, 1460) | Khuôn chìa | Đế 240 mm in chìa. Tối đa một dấu, giữ nguyên khối lượng. Trạm II nằm trên bệ vừa hạ. |
| 45 · (1630, 1770) | Chổi rửa | Quét 160 mm trong 1,0 s, rút 0,5 s, nghỉ 2 s. Chỉ gỡ dấu một lần mỗi lần vào. |
| 65 · (2330, 1770) | Ổ chìa | Ổ 220 mm chấp nhận mặt chìa lệch tối đa 30°. Khép viền rồi xóa dấu. |
| 96 · (3380, 2080) | Bàn nâng | Bệ rộng 260 mm, hành trình 240 mm trong 0,9 s, gọi lại từ hai bờ. |
| c5 · (4430, 1770) | Đĩa | Mặt đĩa 200 mm hạ 18 mm, đèn lõi khép vòng. Chốt một chiều. |
| e7 · (5130, 2390) | Chắn cửa | Lá thu 300 mm theo ray riêng khi đã sáng đủ mạch và bệ dừng. Cấm quét qua thân. |

Mỗi ID ghép với `C24`. Đọc bảng mạch của pha bên trên, khóa các cặp theo ID thiết bị, trả cơ quan chưa chốt về bến gần nhất khi hồi. Chỉ cập nhật vùng ray quét khi bệ đổi chỗ. Dấu tạm trên 32 hạt giữ cùng khối lượng. Khôi phục diện mạo tại khoảng trống. Dữ liệu đường giải cho QA tách khỏi game.

## 6. Hình ảnh, animation và phản hồi

Phòng Lab kính trong, khung satin. Nguồn và đích cùng hình và màu, mạch in trên mặt kính thật. Ánh viền và tiếng khớp chỉ phát khi tiếp xúc hợp lệ. Đích chưa mở giữ viền đứt. Không để thanh trượt, thân E10 hoặc HUD che vùng nhả. Sau khi đủ hạt hiển thị +540 XP lần đầu · +180 XP mỗi lần thắng lại và dòng +3 Drops riêng khi đủ ba sao. Chờ người chơi bấm tiếp. Chưa có ảnh bản chạy.

## 7. Độ khó và ngân sách runtime

| Mục | Mục tiêu mẫu | Kết quả thực tế |
|---|---|---|
| Nhịp | 30 chặng giữa các điểm trong phòng trước cú thoát, 4 quyết định chính, dự trù 72–126 giây | Chưa đo số cú và thời gian |
| Áp lực liên tục | Cho phép dừng tại bệ trước từng rãnh | Chưa đo người chơi |
| Chơi lại | Lần thử biến thể 1 · Giữ nguyên cả ba dấu qua hai chổi. Lần 2 · Bật qua chổi ngay lần mở đầu, cho phép chờ trước khi in. Có thể bỏ mục tiêu mà vẫn nhận đủ XP ôn. | Cần đo chọn bài |
| Chi phí | 32 hạt, chỉ bật hiệu ứng gần camera, một thanh nguy cơ, không cấp phát mỗi khung | Chưa profile |

## 8. Chơi thử và hồi quy

- [Chạy kiểm tra dữ liệu](../foundry.py) · 2 trường hợp tuyến và booster, 20 trường hợp bỏ chốt hoặc thiếu hạt. Kiểm tra logic giả lập, chưa có solver vật lý.
- Ca riêng · **Bị cả hai chổi quét, quay lại máy cũ rồi thoát app. Tải lại chỉ có một dấu hợp lệ.** Thử cùng lực tối thiểu, lực kéo tối đa, E0/E10, đủ ba sao không lấy booster và cả nhặt rồi bỏ lượt. Thử chạm ngược, bám tắt qua trần và quay lại sau mỗi chốt.
- Dựng xong chạy solve, đi lạc 120 giây mỗi hốc, quay nền lúc ngắm và lúc bệ đi, khóa máy, Retry, nạp save. Không được nhận dư trợ lực hoặc có hạt kẹt. Ghi ngón tay, trạng thái chốt và đường hạt. Cần test điện thoại và tablet.

## 9. Bằng chứng hiệu năng trên thiết bị

Đối chứng C20 cùng máy và thiết lập. Đo đoạn chìa sau, cửa cuối và toàn trận, 3 lượt sau làm nóng rồi lặp 10 phút. Ghi CPU/GPU, p50/p95/p99/max, khung trên 33,3 ms, GC, bộ nhớ và nhiệt theo [quy tắc mobile](../../../../COGHE_MOBILE_PERFORMANCE.md). Tất cả số đo, log, cấu hình máy và bằng chứng hình còn thiếu.

## 10. Tích hợp, tương thích và nghiệm thu

Đích kế C25. Dùng save v15 theo [bảng XP và chuyển đổi v14](../BALANCE.md), khóa giao dịch bằng ID vé, test tắt app giữa ghi và thưởng, lặp thắng và khôi phục hai slot. Chỉ bật qua cờ nội dung sau khi chứng minh đường giải thật, không hạ phiên bản save khi tắt cờ. Hồ sơ PF1 chưa được nghiệm thu.
