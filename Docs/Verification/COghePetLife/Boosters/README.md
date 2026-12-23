# COghe · Thử trợ lực trong Campaign

[Bể kính và hiệu năng 30 phòng trên iPhone](../TankGC/review.html) · [13 ảnh chụp trong game](review.html) · [Vị trí từng vật phẩm](../../../LevelDesign/COghe/PetFoundry/EARLY.md) · [Khoảng nhảy và dòng nước](../../../LevelDesign/COghe/PetFoundry/TIDES.md) · [Nhật ký các lượt thử](trials.txt)

Bản macOS nằm tại `Builds/COghePetLife`. Mở `COghe - Campaign Lab.command` để thử 30 phòng với COghe E4 tạm thời. Thoát ứng dụng để kết thúc phiên. Tiến độ chơi thường được giữ nguyên. Bốn trợ lực được nhặt miễn phí trong phòng, chưa gắn video quảng cáo.

## Năm lượt nên chơi thử

| Phòng | Thao tác | Dấu hiệu cần thấy |
|---|---|---|
| C11 | Lấy tia chớp, kéo ngắn rồi kéo hết tầm. Mở cờ ở chốt 11 rồi để rơi xuống sàn. | Vệt đỏ khi phóng. Thả nút cờ sớm sẽ hủy. Giữ đủ 2 giây sẽ bay lên bệ, giữ các sao và chốt đã mở. |
| C12 | Lấy khiên, ở lại bệ laser số 6 qua đếm ngược rồi rời bệ và đáp lại. | Mỗi lần đáp chỉ bắn một lần sau 3 giây. Mỗi phát làm vỡ một lớp. Khi mất cả ba lớp, phát kế tiếp gây bỏng và hiện Retry. |
| C16 | So sánh hai lượt lặn cùng chỉ số Sức bền, một lượt nhặt bình và một lượt bỏ qua. | Khi có bình, thanh khí báo “1/2 drain”. Tốc độ tiêu thụ giảm một nửa. |
| C20 | Mở van, để bè nổi cao rồi trở về cờ. | Các van giữ trạng thái. Có thể tiếp tục từ cờ qua bè lên bệ cao và đến cửa. |
| C23 và C30 | Thử hai nhánh khi nước dâng tới giới hạn, nhảy ngược dòng và quan sát khoảng cách các bệ cuối. | Có đường đi khi bỏ qua trợ lực. Bình kéo dài khoảng lặn và cú bật mạnh giúp vượt dòng. |

## Phạm vi đã đo

Các lượt kiểm tra tự động dùng Unity Player trên Mac qua nhiều vòng chỉnh sửa. 30 và 60 Hz là nhịp mô phỏng trong bài thử. Chưa đo FPS hoặc cảm giác ngón cái trên điện thoại ở bản này.

- `all1` hoàn thành liên tiếp C01–30 từ bản đồ bằng thao tác kéo. `r1` hoàn thành 20/20 phòng C11–30 với mục tiêu ba sao. `b1` hoàn thành cùng 20 phòng ở chỉ số tối thiểu khi vô hiệu hóa nhặt trợ lực. Các phòng nước được kiểm tra lại sau khi chỉnh địa hình trong `wet3`, đạt 23/23 lượt.
- Đo tốc độ phóng tối đa ở C11 từ 3,4 lên 5,1 m/s. Tại C16 với Sức bền tối thiểu, lượng khí tiêu thụ từ 20% xuống 10% mỗi giây. C05 và C17 xác nhận khiên đỡ bọ và cá. C12 xác nhận ba lần bảo vệ rồi thua ở lần thứ tư.
- Đã thử bay về cờ và đi tiếp qua cửa ở cả 20 phòng C11–30. C11 có thêm tình huống rơi sát đáy, thả sớm rồi giữ đủ 2 giây. Thử tải lại cờ đã kích hoạt tại C11, C16, C20, C23 và C30.
- Vòng kiểm tra cuối `qa4` đạt 19/19, `frames4` đạt 3/3 và `tablet4` đạt 2/2 ở khung hình 768 × 1024. Ảnh minh họa chụp ở 430 × 932, các lượt có và không có khiên được ghi riêng.

## Hai lỗi giữ lại trong nhật ký để đối chiếu

1. Ở `qa2`, nhánh phụ C23 mắc dưới bệ khi nước cao. Đã nâng nhóm bệ P5–P9. Lượt `qa3/C23-alt-rank` và cả hai nhánh khi nước dâng tối đa đã qua, gồm lượt không nhặt trợ lực.
2. Ở `qa3`, bộ điều khiển thử C20 sau khi gọi về cờ vẫn nhắm vào vách cũ khi bè đã nổi. Đã sửa đường thử qua P19 → P20 → P23 → P24. Hai lượt `qa4/C20-finish-recall` ở 30 và 60 Hz giữ đủ 24 chốt và ra cửa mà không dùng cứu hộ tự động.

## Chạy lại từ thư mục gốc

```sh
python3 Tools/build-pet-life.py
bash Tools/Tests/PetPlayer.sh boosters
bash Tools/Tests/PetCampaign.sh
```

Lệnh `boosters` gom các tình huống đã chạy theo từng nhóm. [Nhật ký](trials.txt) chỉ lưu các dòng kết quả và số đo cần thiết của từng nhóm.
