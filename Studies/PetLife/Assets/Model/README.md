# Pet Life · Tiến độ Campaign v19

Bản đồ có **C01–C40**. Chỉ số `room` trong code bắt đầu từ 0. Giữ thứ tự phòng và mức tiêu hao năng lượng mỗi lượt. Lượt đã thanh toán và phòng từng vượt vẫn được mở lại theo hồ sơ.

| Phòng | Hình thái tối thiểu | Tổng điểm luyện tập tối thiểu | Khoảng XP lần đầu |
| --- | --- | ---: | ---: |
| C01–C03 | E0 | 0 | 3–15 |
| C04 | E1 | 0 | 21 |
| C05 | E2 | 15 | 27 |
| C06–C07 | E2 | 25 | 33–39 |
| C08–C15 | E2 | 30 | 45–144 |
| C16–C20 | E3 | 50 | 168–303 |
| C21–C25 | E4 | 120 | 351–624 |
| C26–C30 | E5 | 230 | 720–1.269 |
| C31–C35 | E5 | 230 | 1.461–2.565 |
| C36–C40 | E6 | 390 | 2.952–5.169 |

Sau khi qua C30, COghe có thể vào C31 ngay nếu còn đủ năng lượng và độ no. C36 yêu cầu đúng tổng điểm tối thiểu của E6. Mỗi lượt trừ 6 năng lượng và 4 độ no. Thử lại cùng vé không trừ lần nữa.

| Phòng | C31 | C32 | C33 | C34 | C35 | C36 | C37 | C38 | C39 | C40 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| XP lần đầu | 1.461 | 1.683 | 1.938 | 2.229 | 2.565 | 2.952 | 3.396 | 3.906 | 4.494 | 5.169 |
| XP chơi lại | 487 | 561 | 646 | 743 | 855 | 984 | 1.132 | 1.302 | 1.498 | 1.723 |

[Bảng thưởng và các mốc cấp](../../../../Docs/LevelDesign/COghe/PetFoundry/BALANCE.md) dùng số chia hết cho 3. Đọc giá lần đầu qua `FirstCampaignXP(room)`, còn `CampaignXP(room)` cho biết giá trị thực tế của lượt hợp lệ. C01–C03 đạt lần lượt 3, 9 và 24 XP cộng dồn. Sau ăn, tắm và chơi đạt 30 XP. C04 đưa tổng lên 51. Từ lần thắng thứ hai, mọi phòng đều trả đúng 1/3 giá lần đầu, kể cả ôn cơ bản giữ nguyên hạng. Không cộng điểm luyện hoặc tinh thạch khi vượt Campaign. Chế độ `PracticeOnly` không trả thưởng.

Sau C10, `CampaignReplay` bước thêm 7 trong các chương hoàn tất, nên đi qua đủ 10, 20, 30 hoặc 40 phòng. `CampaignFallback` đề xuất một phòng cơ bản. Mọi phòng đã qua có thể ôn bất cứ lúc nào, kể cả trước C10. Giữ `LastMission` trong dữ liệu để tương thích. Giá trị này không còn điều khiển tiền thưởng.

## Lưu và nâng cấp

- **v19** được dùng khi có dữ liệu C31–C40, kể cả vé đang chơi, vị trí ôn tập hoặc quyền mở phòng. Quyền mở phòng dùng 64 bit. Mỗi phòng lưu mã cố định 1 byte, số lần thắng 4 byte và kỷ lục sao 1 byte. Cách này giữ riêng tiến độ C33–C40 và C01–C08. Mốc an toàn `AirStop` trong bố cục Magnet cũ từ 1 đến 64. C11–C40 hiện dùng bit 7 đánh dấu bố cục tự do, các bit thấp lưu ba chốt độc lập, điểm hồi và trạng thái vách nứt. Khi vào lại vé cũ, `PrepareFreeChamber` giữ mã vé và lượt đã trả, chỉ bỏ dữ liệu vị trí của phòng cũ. Không đặt lại sao kỷ lục, số lần thắng hoặc tiến độ. Hồ sơ v16–v18 giữ bố cục cũ khi chưa cần lưu dữ liệu chương mới.
- **v18** ghi ngày nhận quà, ngày hồi năng lượng, trạng thái nhân đôi quà, hồi sinh và trứng. v19 vẫn giữ các trường này. Bộ đếm hồi booster miễn phí trong `PetAdPolicy` đọc hồ sơ PAD1 cũ và dùng 64 bit trong PAD2. Thắng lại cùng một phòng vẫn chỉ tính một lần trong chu kỳ ba phòng khác nhau.
- **Bản thử Ad Lab** dùng v17 khi chưa cần v18 hoặc v19 trong lúc ủ trứng và khi chờ xem xong hoạt cảnh nở. `BeginIncubation` trừ chi phí cùng lần ghi với gene, màu và đồng hồ riêng của trứng. Khi đóng ứng dụng, nhu cầu chỉ được giữ nguyên đến đúng giờ nở. Mở Album, xem lại hoặc chạm vào trứng không thay đổi thời gian. `Hatch` thêm hình thái vào Album khi người chơi chủ động bấm, không trừ tiền lần nữa. `AcknowledgeHatch` kết thúc trạng thái chờ sau hoạt cảnh. Hồ sơ chưa có dữ liệu mới vẫn dùng v16.
- Từ E5, một video mô phỏng đã xem đủ có thể trừ 300 giây nếu còn ít nhất 300 giây lúc chọn. Kiểm tra mã trứng và số lần giảm đã dùng để loại thông báo trùng hoặc gửi muộn. Xem [bảng chờ E1–E10](../../../../PLANS/pet-life/campaign-ads/PLAN.md#6-chờ-tiến-hoá-và-giảm-5-phút) và chạy `bash Tools/Tests/PetIncubation.sh` từ gốc dự án.

- v15 dùng XP 64 bit. Khi đọc v1–v14, kiểm tra luật số chẵn và bội 10 của định dạng nguồn trước khi đổi ngưỡng. `PetArchive.ReadXP` giữ cấp đã đạt và làm tròn tiến độ trong cấp lên. Ba phòng hướng dẫn đã nhận 8 XP theo luật cũ được giữ nguyên. Phòng còn lại nhận theo giá mới. `PetLifeModel.FloorXP` và `LevelForXP` cùng phục vụ mở khoá, tiến hoá và hiển thị.
- v15 lưu thêm 1 byte `Booster` ngay sau 64 bit sao. Hồ sơ cũ hoặc chưa có vé mặc định 0. Khôi phục giữa phòng giữ trạng thái trên vé. `ResetChamber` xoá hiệu lực khi thử lại, giữ ký sinh trùng đã gặp. C21–C30 dùng lại `AirStop` cho mốc an toàn 1–42, kể cả vùng khô.
- v14 thêm 11 byte sau `ExtraMeals` gồm số ký sinh trùng đang bám (0–3), ba bit đánh dấu các con đã bám trong vé hiện tại, nguyên nhân thua (0, 1 hết khí, 2 bị cắn) và 64 bit lưu kỷ lục sao. Mỗi mã phòng cố định từ 1 đến 32 chiếm hai bit. Bản cũ mặc định các trường mới bằng 0, giữ số sao đang mang trên vé.
- Mỗi lượt lấy đủ ba sao được cộng tối đa 3 Drops vào đúng giao dịch ghi thắng. Lần chăm đầu vẫn tặng 5 Drops riêng. Hết khí hoặc bị cắn khoá thưởng và thao tác cho tới khi bấm Retry. Retry xoá chốt khí, sao của lần thử và cờ thua, giữ chi phí đã trả và ký sinh trùng. Thuốc hoặc tắm hết ba bước gỡ toàn bộ ký sinh trùng.

- Từ v13, thêm một byte `ExtraMeals` ngay trước danh mục phòng, sau phần màu. Bé no từ 90 điểm và nhận tối đa ba món thêm. Bữa ăn khi dưới 90 đặt lại bộ đếm. Bản v12 trở về trước mặc định đã ăn thêm 0 món. Lượng điểm hiện trên đầu bé là phản hồi tức thời, không ghi vào hồ sơ.
- [PetArchive.cs](PetArchive.cs) nối thêm danh mục sau phần màu v11, trước mã kiểm tra. Một byte số phòng rồi từng cặp mã phòng cố định (1 byte) và số lần vượt thử thách (Int32), tổng cộng 151 byte cho 30 phòng ở v15. Không tái sử dụng mã đã phát hành. Khi đọc, ánh xạ lại vé đang chơi, vị trí ôn tập và quyền đã mở theo danh mục đã lưu.
- Với vé Campaign đang chơi ở C16–C20, khi đã chạm trạm khí, v12 nối thêm đúng một byte `AirStop` sau danh mục và trước mã kiểm tra. Giá trị là số chốt đã hoàn tất tại trạm khí gần nhất, tối đa bằng số chốt của căn phòng (20–24). Giữ nguyên các trạm 1–6 của phiên bản cũ, bao gồm khi đang đi toa. Hồ sơ không có byte này vẫn đọc được, mặc định 0. Các chốt không có khí không ghi đè mốc hồi.
- [GlassCircuit](../GlassCircuit.cs) và [TankChamber](../TankChamber.cs) kiểm tra mốc có phải trạm khí của phòng, đưa bệ về cuối các chặng đã chốt, phục hồi trạng thái cửa và đặt COghe trên trạm. C20 còn khôi phục mực nước. Retry đặt lại trạm, giữ vé. [Kiểm tra macOS](../../../../Docs/Verification/COghePetLife/FloodLab/README.md) đã xác nhận tải lại C20 ở chốt 4/6.
- Giữ 31 vị trí gốc trong `Lessons` và `Clears`. C01–C10 chiếm 7–16. Vị trí 17 và 24 vẫn thuộc Sáng tạo và Sức bền. C11–C40 có bộ đếm riêng. Dùng [PetLifeModel](PetLifeModel.cs) với `Clears(1, room)`, `Cleared(1, room)` và `Rank(1, room)`. Dữ liệu giả lập dùng `SetCampaignClears(room, count)`.
- Phòng chưa có trong hồ sơ cũ bắt đầu với số lượt thắng bằng 0. Vé đã trừ năng lượng, sao thu dở, hạng và phần thưởng đã nhận vẫn được giữ. Vé luyện tập v9 được hoàn thành theo luật cũ. Nếu bản lưu mới nhất bị hỏng, đọc thế hệ hợp lệ trước đó.

Chạy `bash Tools/Tests/PetCampaign.sh` từ thư mục gốc để kiểm tra chuyển phiên bản, gián đoạn khi nhận thưởng, vòng ôn tập và các mốc mở khóa. Chạy thêm `bash Tools/Tests/PetRewards.sh` và `bash Tools/Tests/PetAdPolicy.sh` để kiểm tra quyền nhận thưởng sau khi đổi phiên bản. Các bộ này mô phỏng kết quả trận đấu. Phần vật lý và điều khiển cần kiểm tra riêng trong trình chơi.
