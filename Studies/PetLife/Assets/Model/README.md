# Pet Life · Tiến độ Campaign v14

Mã trên bản đồ và trong danh mục lưu là **C01–C20**. Chỉ số `room` trong code bắt đầu từ 0. Ví dụ C10 là 9, C11 là 10 và C16 là 15. Mở phòng kế tiếp sau khi đã qua các phòng trước và đáp ứng các ngưỡng dưới đây. Giữ nguyên điều kiện sức khỏe và mức tiêu hao năng lượng mỗi lượt.

| Phòng | Hình thái tối thiểu | Tổng điểm luyện tập tối thiểu | XP lần đầu mỗi phòng |
| --- | --- | ---: | ---: |
| C01–C03 | E0 | 0 | 8 |
| C04 | E1 | 0 | 20 |
| C05 | E2 | 15 | 20 |
| C06–C07 | E2 | 25 | 20 |
| C08–C15 | E2 | 30 | 20 |
| C16–C20 | E3 | 50 | 20 |

Sau C10, `CampaignReplay` xoay vòng trong mười phòng đầu cho tới khi vượt C20, rồi đi qua đủ hai mươi phòng. Thử thách này cho 20 XP mỗi 24 giờ và 8 XP trong lúc chờ. `CampaignFallback` là một phòng cơ bản khác cho 8 XP. Đọc số thưởng thực tế qua `CampaignXP(room)`. Mỗi lượt chỉ nhận một khoản XP. Thắng đủ ba sao cộng 3 Drops, kể cả khi chơi lại ngoài chế độ PracticeOnly. Campaign giữ nguyên chỉ số luyện tập và tinh thạch.

## Lưu và nâng cấp

- v14 thêm 11 byte sau `ExtraMeals` gồm số ký sinh trùng đang bám (0–3), ba bit đánh dấu các con đã bám trong vé hiện tại, nguyên nhân thua (0, 1 hết khí, 2 bị cắn) và 64 bit lưu kỷ lục sao. Mỗi mã phòng cố định từ 1 đến 32 chiếm hai bit. Bản cũ mặc định các trường mới bằng 0, giữ số sao đang mang trên vé.
- Mỗi lượt lấy đủ ba sao được cộng tối đa 3 Drops vào đúng giao dịch ghi thắng. Lần chăm đầu vẫn tặng 5 Drops riêng. Hết khí hoặc bị cắn khoá thưởng và thao tác cho tới khi bấm Retry. Retry xoá chốt khí, sao của lần thử và cờ thua, giữ chi phí đã trả và ký sinh trùng. Thuốc hoặc tắm hết ba bước gỡ toàn bộ ký sinh trùng.

- Từ v13, thêm một byte `ExtraMeals` ngay trước danh mục phòng, sau phần màu. Bé no từ 90 điểm và nhận tối đa ba món thêm. Bữa ăn khi dưới 90 đặt lại bộ đếm. Bản v12 trở về trước mặc định đã ăn thêm 0 món. Lượng điểm hiện trên đầu bé là phản hồi tức thời, không ghi vào hồ sơ.
- [PetArchive.cs](PetArchive.cs) nối thêm danh mục sau phần màu v11, trước mã kiểm tra. Một byte số phòng rồi từng cặp mã phòng cố định (1 byte) và số lần vượt thử thách (Int32), tổng cộng 101 byte cho 20 phòng. Không tái sử dụng mã đã phát hành. Khi đọc, ánh xạ lại vé đang chơi, vị trí ôn tập và quyền đã mở theo danh mục đã lưu.
- Với vé Campaign đang chơi ở C16–C20, khi đã chạm trạm khí, v12 nối thêm đúng một byte `AirStop` sau danh mục và trước mã kiểm tra. Giá trị là số chốt đã hoàn tất tại trạm khí gần nhất, tối đa bằng số chốt của căn phòng (20–24). Giữ nguyên các trạm 1–6 của phiên bản cũ, bao gồm khi đang đi toa. Hồ sơ không có byte này vẫn đọc được, mặc định 0. Các chốt không có khí không ghi đè mốc hồi.
- [GlassCircuit](../GlassCircuit.cs) và [TankChamber](../TankChamber.cs) kiểm tra mốc có phải trạm khí của phòng, đưa bệ về cuối các chặng đã chốt, phục hồi trạng thái cửa và đặt COghe trên trạm. C20 còn khôi phục mực nước. Retry đặt lại trạm, giữ vé. [Kiểm tra macOS](../../../../Docs/Verification/COghePetLife/FloodLab/README.md) đã xác nhận tải lại C20 ở chốt 4/6.
- Giữ 31 vị trí gốc trong `Lessons` và `Clears`. C01–C10 chiếm 7–16. Vị trí 17 và 24 vẫn thuộc Sáng tạo và Sức bền. C11–C20 có bộ đếm riêng. Dùng [PetLifeModel](PetLifeModel.cs) với `Clears(1, room)`, `Cleared(1, room)` và `Rank(1, room)`. Dữ liệu giả lập dùng `SetCampaignClears(room, count)`.
- Hồ sơ cũ bắt đầu C11–C20 với số lượt thắng bằng 0. Vé đã trừ năng lượng, sao thu dở, hạng và phần thưởng đã nhận vẫn được giữ. Vé luyện tập v9 được hoàn thành theo luật cũ. Nếu bản lưu mới nhất bị hỏng, đọc thế hệ hợp lệ trước đó.

Chạy `bash Tools/Tests/PetCampaign.sh` từ thư mục gốc để kiểm tra chuyển phiên bản, gián đoạn khi nhận thưởng, vòng ôn tập và các mốc mở khóa. Bộ này mô phỏng kết quả trận đấu. Phần vật lý và điều khiển cần kiểm tra riêng trong trình chơi.
