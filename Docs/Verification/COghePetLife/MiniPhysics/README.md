# COghe · Vật lý và độ khó của Mini games

21/12/2026 · [Đo Metal trên iPhone 13 Pro Max](iPhone.md) · Pet Life trên macOS · [12 đoạn chơi](review.html) · [Kết quả kiểm tra](checks.txt) · [105 tổ hợp bài và hạng](lessons.csv)

Mở **COghe - All Mini Games.command** trong thư mục `Builds/COghePetLife` sau khi build Mac. Hồ sơ tạm vào thẳng Train với 36 thử thách và 21 bài trong ba nhóm. Các bài trong nhóm bắt đầu ở hạng 1 và tăng hạng khi chơi lại. Không dùng năng lượng hay ghi đè hồ sơ gia đình. Thoát ứng dụng để kết thúc phiên thử. Bản chơi thường vẫn áp dụng mốc mở, chi phí và trả thưởng.

## Đánh giá và thay đổi

Trước đợt chỉnh này, nhóm phản xạ đã tăng số đích qua bốn hạng. Vấn đề còn lại là một số trò cho phép lặp lại cùng cách chơi đến cuối. Giữ tay liên tục khi lặn hay ngắm thẳng vào kẹo dễ làm người chơi bỏ qua cơ quan. Một số bài xếp ống xoay được ít bước hơn dự kiến. Kết quả bên dưới đo cách chơi mẫu sau khi sửa.

| Trò | Quyết định mới hoặc thay đổi chuyển động | Dấu hiệu cần quan sát khi chơi thử |
|---|---|---|
| [Smash Lab](../../../LevelDesign/COghe/PetSmashLab/README.md) | Thân có đà, lò xo cần cú nhẹ. Kết hợp với giáp và ô nổ. | Hạng 3, kéo tối đa vào lò xo rồi thử một vạch. |
| [Candy Vault](../../../LevelDesign/COghe/PetCandyVault/README.md) | Dây co về neo trước khi phóng. Chạm trống thật mới bật khoá. | Hạng 4, viên thứ tư có hai khoá. Thử kích một trống rồi hụt. Trống đó vẫn sáng. |
| [Living Bridge](../../../LevelDesign/COghe/PetLivingBridge/README.md) | Tốc độ lăn phụ thuộc độ dốc và góc đổi hướng. Hạng 3–4 thêm một rồi hai chốt điện. | Tháo một chốt đã nối và kiểm tra khoá tương ứng đóng lại. |
| [Bubble Dive](../../../LevelDesign/COghe/PetBubbleDive/README.md) | Lực nổi, lực cản, quán tính ngang và dòng nước tác động lên thân. | Hạng 4, thử giữ suốt rồi nhả khi qua vòng tím ở đích 3, 7, 11, 14. |
| Achoo! | Lực bật theo độ nén khi nhả. | Để hai luồng đi qua rồi bật trước luồng thứ ba. |
| Snack Snap | Đồ ăn nảy khỏi khay mất một phần vận tốc, thêm món mồi. | Nhìn ảnh mẫu trước khi phóng lưỡi. |
| Tentacle Beat | Mặt trống lún rồi hồi. | Đợi nhịp nghỉ, vuốt xuống trống thấp. |
| Jelly Juggle | Thân có quãng phanh. Đỡ lệch tâm thay đổi đường bóng, đà ngang liên tục qua đỉnh nếu chưa chạm gì. | Hạng 4, chỉnh đường chấm vào chuông rồi thử để bóng rơi, nảy và lăn. |
| Freeze Flash | Giữ biểu cảm trong khi thân vẫn tiếp đất. | Chọn đúng máy lúc ống kính lia và đèn đổi màu. |
| Power gym | Tạ có quán tính. Tải nặng và đoạn dốc cần đổi lực hãm. | So sánh kéo qua vạch và hãm đúng vạch trong Power Circuit. |
| Puzzle lab | Thêm cặp nhớ, khớp phải xoay hai nấc, hai đầu ra cùng sáng. Đã đặt chân COghe đúng mặt bục. | Lab Remix hạng 5 có 33 thao tác mẫu. Kiểm tra ống rời không dẫn mực. |
| Race track | Chạy lấy đà, nhảy theo quỹ đạo, tiếp đất theo nhịp và giữ chuỗi đúng phách. | Xen cúi người, nhảy đôi, đổi chân và lên dốc. |

[Chi tiết năm trò phản xạ](../../../../Studies/PetLife/Assets/Training/Agility.md) · [Thiết kế và cách giải 21 bài](../../../../Studies/PetLife/Assets/Training/README.md)

## Bằng chứng và giới hạn

- 9 trò × 4 hạng × 32 giá trị khởi tạo × 6 tần số mô phỏng cho 6.912 lượt hoàn tất, có bật và tắt giảm chuyển động. Thời gian ngắn nhất của đường chơi mẫu ở mỗi hạng sau dài hơn thời gian dài nhất ở hạng trước trong cùng trò. Mục tiêu của năm trò phản xạ tăng 3 → 5 → 7 → 9. Giữ và rê liên tục có thể giải nhiều đích bằng một lần đặt ngón.
- 21 bài × 9 mốc số lần thắng × 4 tần số × 2 kiểu vào bài cho 1.512 lượt hoàn tất. Có thử huỷ giữa chừng và thao tác lung tung trước khi giải. Ở 60 Hz, kiểm tra thêm từng hàng và từng cột trong bảng 21 bài × 5 hạng. Số lần đặt ngón của đường giải mẫu tăng ở cả hai chiều. Các bài sau hạng 5 đổi đề ở mức Mix.
- Bản Mac chạy Unity 6000.3.19f1 trên Apple M5. 12 đoạn trích từ khung hình Metal 430 × 932, mỗi đoạn 126 hình ở 30 hình/giây, không thu tiếng. Chín trò ở hạng 4. Ba nhóm minh hoạ bài thứ bảy ở hạng 1. Kiểm tra logic bổ sung ở 768 × 1024 chạy không kết xuất hình. Các lượt chạy lặp lại không cộng vào tổng trên.
- Các thử nghiệm xác nhận có đường chơi qua, kiểm tra phí và thưởng, có kiểm tra nhạc hiệu bằng sự kiện. Đã đo riêng FPS trên iPhone bằng thao tác tự động. Chưa đánh giá thao tác tay trên điện thoại. Độ khó cảm nhận cần đánh giá riêng qua tỷ lệ hụt và số lần chơi lại của người chơi. Đặc biệt quan sát thời gian chờ kẹo lăn ở Living Bridge hạng 4 và độ dễ nhận ra vòng tím ở Bubble Dive.

## Chạy lại từ gốc dự án

```sh
python3 Tools/build-pet-life.py
bash Tools/Tests/PetPlayer.sh mini-sampler
bash Tools/Tests/PetPlayer.sh mini-games
bash Tools/Tests/PetPlayer.sh agility
bash Tools/Tests/PetPlayer.sh agility-tablet
bash Tools/Tests/PetPlayer.sh mini-reel
bash Tools/Tests/PetPlayer.sh arcade
bash Tools/Tests/PetGestures.sh
bash Tools/Tests/PetLife.sh
bash Tools/Tests/PetCampaign.sh
bash Tools/Tests/PetGlassIntro.sh
```

Các bộ thử trên chạy với hồ sơ tạm. Trong thư mục `Artifacts/PetLifeRuns/mini-reel`, 12 chuỗi hình có số từ 0–11. Mỗi chuỗi bắt đầu ở 0000. Tên tệp MP4 trên trang xem dùng cùng số với chuỗi nguồn.
