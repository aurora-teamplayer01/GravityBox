# Kinh nghiệm Campaign · C01–C30

**Mỗi lần thắng lại nhận đúng một phần ba XP của lần thắng đầu tại chính phòng đó.** Người chơi chọn phòng nào cũng được. Màn đề xuất chỉ giúp tìm bài để ôn. Booster, số lần thử trong một lượt, số sao, ngày nuôi và việc có xem quảng cáo đều không thay đổi XP.

Bảng giá và thang cấp đã được tích hợp vào mô hình C# của Pet Life. [Mô phỏng độc lập](balance.py) sinh tài liệu này và [bảng số liệu](economy.json). Kết quả kiểm tra cuối trang chạy bằng Mono trên hồ sơ thử tạm thời. Đối chiếu với [mô hình hiện hành](../../../../Studies/PetLife/Assets/Model/PetLifeModel.cs), [trạng thái](../../../../Studies/PetLife/Assets/Model/PetState.cs), [save v15](../../../../Studies/PetLife/Assets/Model/PetArchive.cs) và [kịch bản kiểm thử](../../../../Tools/Tests/PetCampaign.cs).

## Cách trao thưởng

- Chụp số lần đã thắng trước khi ghi kết quả. Lần đầu dùng `first[room-1]`. Từ lần kế tiếp dùng `replay[room-1]`, kể cả ôn cơ bản giữ nguyên rank hoặc chọn liên tiếp cùng phòng. Mảng dùng thứ tự C01–C30, khi nạp save phải tra ID bền vững.
- Vẫn cho **+3 Drops** nếu nhặt đủ ba sao. Giữ riêng thưởng này và bộ quà kết thúc chăm đầu tiên. Campaign không tự tăng bốn chỉ số luyện tập. Điều kiện mở màn và chi phí chơi lại giữ nguyên.
- Bỏ điều kiện thưởng theo đồng hồ, phòng luân phiên, lần ôn trước và nhánh +8/+20. Khi muốn gợi ý phòng ôn, nhảy bảy vị trí trong 10, 20 hoặc 30 phòng đã hoàn thành trọn chương. Bước ba cũ bỏ sót 20 phòng trong vòng 30. Người chơi luôn có quyền chọn một phòng đã qua khác.
- Chỉ trả một lần sau khi thắng và lưu thành công. Khoá giao dịch là ID của lượt đã trả năng lượng. Thua, bỏ, luyện thử, nhấn nhận hai lần hoặc khôi phục một lượt đã nhận đều cộng 0. Thử lại trong cùng lượt không tạo lượt thắng mới. Tách phần thưởng của ba phòng hướng dẫn khỏi lượt thường nhưng cùng gọi bảng giá.
- Hiển thị ngay ở thẻ phòng và trên phiếu thắng. Chẳng hạn C30 ghi **+1.269 XP** lần đầu, sau đó **Replay · +423 XP**. Thanh XP chạy qua từng ngưỡng thực tế vì một lượt có thể vượt nhiều cấp. Đừng chỉ dùng cấp cuối và cấp trước nó để vẽ.

## Bảng trả thưởng

Tăng ít nhất 15% sau mỗi phòng, mọi số đều chia hết cho ba. C01–10 cộng 309, C11–20 cộng 1.692, C21–30 cộng 7.266 XP. Hai cột cuối chỉ tính mỗi phòng thắng một lần, chưa tính chăm và tập.

| Phòng | Lần đầu | Tăng | Mỗi lần lại | Cộng dồn | Lv |
|---|---:|---:|---:|---:|---:|
| C01 | 3 | — | 1 | 3 | 1 |
| C02 | 6 | 100,0% | 2 | 9 | 1 |
| C03 | 15 | 150,0% | 5 | 24 | 2 |
| C04 | 21 | 40,0% | 7 | 45 | 3 |
| C05 | 27 | 28,6% | 9 | 72 | 4 |
| C06 | 33 | 22,2% | 11 | 105 | 4 |
| C07 | 39 | 18,2% | 13 | 144 | 5 |
| C08 | 45 | 15,4% | 15 | 189 | 5 |
| C09 | 54 | 20,0% | 18 | 243 | 6 |
| C10 | 66 | 22,2% | 22 | 309 | 6 |
| C11 | 78 | 18,2% | 26 | 387 | 7 |
| C12 | 90 | 15,4% | 30 | 477 | 8 |
| C13 | 105 | 16,7% | 35 | 582 | 9 |
| C14 | 123 | 17,1% | 41 | 705 | 9 |
| C15 | 144 | 17,1% | 48 | 849 | 10 |
| C16 | 168 | 16,7% | 56 | 1.017 | 11 |
| C17 | 195 | 16,1% | 65 | 1.212 | 12 |
| C18 | 225 | 15,4% | 75 | 1.437 | 13 |
| C19 | 261 | 16,0% | 87 | 1.698 | 14 |
| C20 | 303 | 16,1% | 101 | 2.001 | 15 |
| C21 | 351 | 15,8% | 117 | 2.352 | 17 |
| C22 | 405 | 15,4% | 135 | 2.757 | 18 |
| C23 | 468 | 15,6% | 156 | 3.225 | 20 |
| C24 | 540 | 15,4% | 180 | 3.765 | 23 |
| C25 | 624 | 15,6% | 208 | 4.389 | 25 |
| C26 | 720 | 15,4% | 240 | 5.109 | 28 |
| C27 | 831 | 15,4% | 277 | 5.940 | 32 |
| C28 | 957 | 15,2% | 319 | 6.897 | 36 |
| C29 | 1.101 | 15,0% | 367 | 7.998 | 40 |
| C30 | 1.269 | 15,3% | 423 | 9.267 | 46 |

## Thang cấp và nhịp mở màn

Nếu cứ thêm 40 XP mỗi cấp sau Lv3, 9.267 XP đã đưa pet lên **Lv233**. Phương án dưới đây đưa pet tới **Lv46** sau cùng số XP. Tốc độ lột xác vẫn phụ thuộc số bài tập, ngày nuôi, điều kiện chăm sóc và tài nguyên của từng giai đoạn.

- Giữ Lv1, Lv2, Lv3 tại 0, 10, 30 XP. C02 kết thúc ở 9 XP, C03 lên Lv2. Ba hành động chăm tiếp theo đưa pet tới Lv3. Hướng dẫn vẫn chặn mở tính năng sớm.
- Từ Lv3, lên thêm một cấp tốn 40, 60, 80… tới 240 XP ở Lv13 → Lv14. Giữ 240 tới Lv86. Từ Lv86 → Lv87 tốn 240, sau đó mỗi bậc tăng thêm 240 cho tới 2.400 rồi giữ nguyên. Áp dụng cùng công thức cho thanh cấp, mở đồ chơi, thời gian ngủ, điều kiện tiến hoá và save.
- C21–25 yêu cầu đã qua phòng trước, E4 và tổng chỉ số 120. C26–30 tương ứng E5 và 230. Hai tổng này đã nằm trong điều kiện E4/E5 chuẩn. Không chồng thêm khoá theo ngày. Nếu phòng kế đang khóa, ưu tiên đúng hoạt động còn thiếu. Cho ôn phòng đã qua khi cần thêm XP.
- Giữ một trận Campaign thắng trong mỗi giai đoạn từ E2, C04 bắt buộc từ E1. Tiếp tục áp dụng đủ bốn chỉ số chăm từ 60, tối thiểu từng môn, số đơn vị tập mới, Drops và tinh thạch. Mốc XP không tự cấp quyền tiến hoá.

| Đích | Lv tối thiểu | XP tối thiểu | Ngày nuôi tối thiểu | Đơn vị tập mới |
|---|---:|---:|---:|---:|
| E1 | 3 | 30 | 1 | 1 |
| E2 | 3 | 50 | 1 | 4 |
| E3 | 6 | 210 | 2 | 7 |
| E4 | 11 | 910 | 3 | 12 |
| E5 | 17 | 2.290 | 5 | 22 |
| E6 | 25 | 4.210 | 8 | 32 |
| E7 | 34 | 6.370 | 12 | 44 |
| E8 | 49 | 9.970 | 17 | 59 |
| E9 | 70 | 15.010 | 23 | 79 |
| E10 | 86 | 18.850 | 30 | 98 |

**Ngân sách thời gian đề xuất, chưa đo bằng người chơi.** Intro 30 giây, ba phòng mỗi phòng 40, chăm 90, chuyển màn 15, ủ E1 15 và biến hình 15 đưa E1 tới phút 4 giây 45. Tiếp theo C04 60 giây, ba lượt tập mỗi lượt 45, chuyển màn 30, ủ E2 30 và biến hình 15 đưa E2 tới phút 9 giây 15. Dư 45 giây cho một lần thử lại trước mốc 10 phút. Chưa cộng thời gian quảng cáo hoặc các thao tác nghỉ. Đây là mục tiêu thời lượng của tuyến nhanh. Kịch bản C# có thêm thời gian thử đồ chơi và phơi nắng đạt E2 sau 11 phút 44 giây. Cần đo lại với người chơi. Các mốc ủ lấy từ [kế hoạch kiếm tiền](../../../../PLANS/pet-life/campaign-ads/PLAN.md).

## Mô phỏng nhịp chơi

Bảng ghi **ngày đạt mốc**. Cột XP và Lv chốt ngay khi đạt E10. Ngày 1 chơi hết hướng dẫn tới E2 rồi tiếp tục lịch. Các lượt trong bảng là lượt thêm sau hướng dẫn.

| Lượt/ngày | Chọn khi phải ôn | C30 | E3 | E6 | E9 | E10 | Tổng XP | Lv |
|---:|---|---:|---:|---:|---:|---:|---:|---:|
| 2 | Xoay vòng | 26 | 5 | 31 | 93 | 126 | 19.780 | 88 |
| 2 | Phòng cao nhất | 26 | 5 | 31 | 93 | 126 | 51.400 | 104 |
| 4 | Xoay vòng | 14 | 3 | 20 | 66 | 91 | 25.646 | 93 |
| 4 | Phòng cao nhất | 14 | 3 | 20 | 66 | 91 | 74.770 | 113 |
| 8 | Xoay vòng | 9 | 2 | 13 | 44 | 61 | 31.189 | 95 |
| 8 | Phòng cao nhất | 9 | 2 | 13 | 44 | 61 | 98.555 | 123 |
| 4 | Xoay vòng, +8 chăm | 13 | 3 | 19 | 65 | 90 | 25.852 | 93 |
| 4 | Xoay vòng, bỏ lượt | 16 | 3 | 21 | 67 | 92 | 22.607 | 91 |

**Điểm đáng chú ý.** Với 4 lượt/ngày, người chơi có thể qua C30 ngày 14 rồi còn 77 ngày trước E10. Đây là rủi ro lặp nội dung. Nên có biến thể tự chọn sau C30 như thử thách không dùng booster, thu đủ sao hoặc đổi đường qua phòng. Giữ nguyên điều khiển và XP ôn. Đừng lấy việc quay lại cùng phòng làm điều kiện xem quảng cáo.

Chơi lại phòng cao nhất ở cùng nhịp tăng tổng XP từ 25.646 lên 74.770. Cả hai vẫn cần tới ngày 91 để đủ đơn vị luyện. Nếu chỉ tăng 240 XP/cấp mãi, trường hợp cực đoan này đạt Lv319. Đoạn giãn sau Lv86 đưa về Lv113. Người chơi vẫn có thể mở đồ sớm và chạm mức ngủ một giờ sớm hơn. Chỉ riêng 23 lượt ôn C30 sau khi hoàn thành 30 phòng đã đủ phần XP của E10. Cần theo dõi số ngày chơi cùng một phòng, tỷ lệ bỏ khi chờ ngủ và tỉ lệ đến E6 sau C30.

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
| 0 | 0 | 24 | 30 | 51 |
| 1 | 8 | 21 | 35 | 56 |
| 2 | 16 | 15 | 37 | 58 |
| 3 | 24 | 0 | 30 | 51 |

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
