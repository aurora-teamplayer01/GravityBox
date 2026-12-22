# COghe · Mini games và nút tiến hoá

Ảnh chụp trực tiếp từ bản Unity chạy trên macOS. Bấm vào ảnh để xem kích thước gốc.

| Đầu danh sách | Giữa danh sách | Cuối danh sách |
| --- | --- | --- |
| [![Smash Lab, Candy Vault, Living Bridge và Bubble Dive](first-games.png)](first-games.png) | [![Achoo và Snack Snap](middle.png)](middle.png) | [![Race track, Tentacle Beat, Jelly Juggle và Freeze Flash](games-bottom.png)](games-bottom.png) |
| **Power gym** | **Puzzle lab** | **Race track** |
| [![Sức mạnh](pack-0.png)](pack-0.png) | [![Sáng tạo](pack-1.png)](pack-1.png) | [![Sức bền](pack-2.png)](pack-2.png) |
| **Chọn thử thách** | **Chạm kẹo** | **Đánh đầu** |
| [![Snack Snap](agility.png)](agility.png) | [![Candy Vault](candy.png)](candy.png) | [![Jelly Juggle](juggle.png)](juggle.png) |
| **Giữ để cộng điểm** | **Thưởng sau khi thắng** | **Tiến hoá lần đầu** |
| [![Nạp điểm](charging.png)](charging.png) | [![Nhận thưởng](receipt.png)](receipt.png) | [![Evolve to E1](unlock.png)](unlock.png) |

## Nội dung thay đổi

- 12 thẻ Mini games gồm bốn ảnh gốc, năm trò Agility và ba nhóm luyện tập. Mỗi bài trong ba nhóm có một ảnh riêng, tổng cộng 21 ảnh nhỏ. Ổ khoá, tiến trình và cấp mở khoá vẫn đọc từ hồ sơ người chơi. [Ảnh gốc và câu lệnh tạo ảnh](../../../../Studies/PetLife/ArtSource/TrainingCards.md).
- Trong chín mini game, một đợt sáng xuất phát từ điểm ghi bàn rồi một ngôi sao bay đến bộ đếm. Các bài trong nhóm phụ làm sáng vị trí thao tác đúng và mốc tương ứng. Màn nhận thưởng nhấn lần lượt vào Drops và tinh thể. Số thưởng lấy từ giao dịch đã hoàn tất.
- Nút Evolve có viền hổ phách, ánh phản chiếu lướt qua và huy hiệu ADN khi đủ điều kiện. [Thanh nhấn giữ](ready.png) có đốm sáng chạy theo đầu thanh. Vùng chạm và thời gian giữ không đổi. Chế độ giảm chuyển động giữ nút sáng tĩnh, bỏ các đợt sáng mới.

## Kiểm tra

Chạy trong bản dựng kiểm thử riêng với Unity 6000.3.19f1, trên nền mã nguồn cục bộ của Pet Life tại `978076a5` và các thay đổi trình bày kể trên. Đây là kiểm tra chức năng và ảnh hiển thị. Không dùng kết quả này để suy ra FPS trên điện thoại.

| Lệnh kiểm thử sau khi dựng bằng `python3 Tools/build-pet-life.py` | Phạm vi |
| --- | --- |
| `sh Tools/Tests/PetPlayer.sh mini-games` | 16 thử thách, khôi phục, trừ năng lượng một lần, chọn nhóm bài và ghi thưởng. Hai khung 430 × 932 và 768 × 1024. |
| `sh Tools/Tests/PetPlayer.sh agility` và `agility-tablet` | 20 thử thách Agility, kiểm tra thao tác, khóa bài, điểm, hiệu ứng ghi bàn và phần thưởng ở cả hai khung. |
| `sh Tools/Tests/PetPlayer.sh lessons` | Vượt đủ 21 bài tập phụ ở khung 430 × 860. |
| `sh Tools/Tests/PetPlayer.sh intro` | Chơi từ lần đầu, mở nút E1, nhấn giữ, tiếp tục luyện tập tới E2. |
| `sh Tools/Tests/PetGestures.sh` | 1.512 lượt giải bài phụ ở 15, 30, 60 và 120 Hz, có huỷ thao tác, quay lại và kiểm tra âm thanh. |

[Kết quả trích từ nhật ký](checks.txt) xác nhận đã qua luồng từ intro đến E2, 16 + 20 thử thách ở cả hai khung hiển thị, 21 bài phụ và kiểm tra ghi thưởng khi chơi lại ở hai kích thước màn hình. Mỗi lượt chạy bộ kiểm thử mini game còn mô phỏng 3.072 cách chơi cho bốn trò gốc và 3.840 cho năm trò Agility ở sáu tần số từ 13 đến 120 Hz.

Lưới UI trong 36 thử thách đạt tối đa 7.589 đỉnh trong giới hạn kiểm tra 64.000. Hiệu ứng vẽ trên lưới hiện có, chỉ giữ lần ghi điểm gần nhất trong chuỗi va chạm. Hai tệp minh hoạ mới chỉ dùng khi đóng gói. Atlas LabTools vẫn dùng một texture RGBA32, tăng từ 1.024 × 1.408 lên 1.024 × 2.048, thêm 2,5 MiB khi chưa nén.
