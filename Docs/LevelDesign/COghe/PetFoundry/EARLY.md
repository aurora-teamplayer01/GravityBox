# COghe · Trợ lực Campaign C01–30

[Ảnh Unity và bài thử](../../../Verification/COghePetLife/Boosters/README.md) · [Bố trí](../../../../Studies/PetLife/Assets/LifeBoostMap.cs) · [Luật](../../../../Studies/PetLife/Assets/LifeBoost.cs) · [Hiệu ứng](../../../../Studies/PetLife/Assets/LifeBoostArt.cs) · [Dòng chảy và bước nhảy](TIDES.md)

Người chơi nhặt trực tiếp trong phòng. Bản Ad Lab thử video tự nguyện bằng mô phỏng nội bộ, không mở SDK quảng cáo. Mỗi phòng vẫn phải có đường hoàn thành ở chỉ số tối thiểu khi không nhặt gì.

## Bệ trợ lực trong Ad Lab

Đáp xuống đúng bệ để nhận trợ lực cơ bản ngay. Nếu có nâng cấp hữu ích, chân màn hình hiện hiệu ứng đếm ngược 3 giây. Đứng yên đủ lâu sẽ mở bảng lựa chọn và tạm dừng vật lý. Người chơi có thể giữ trợ lực miễn phí rồi đi tiếp. Chỉ phát video mô phỏng sau khi người chơi chọn xem. Chỉ cấp nâng cấp khi đã xem hết hoặc đã xác nhận dùng lượt miễn phí.

- C01–02 dạy điều khiển. C03 nhận sức mạnh ở bệ 3. C04 thử nâng cấp lần đầu ở bệ 2. C05 nhận khiên tại bệ 1, đủ cho con bọ duy nhất.
- C06 nhận khiên ở bệ 3 rồi sức mạnh ở bệ 4. C07–08 nhận khiên ở bệ 1 rồi sức mạnh ở bệ 2. C09 đặt sức mạnh trên gờ kính sau chốt thứ 3 bên phải. C10 đặt ở bệ 5.
- C11–30 áp dụng bảng bên dưới với ba thay đổi vị trí. C16 chuyển khiên sang bệ 5. C17 và C19 chuyển sức mạnh sang bệ 5. Bình oxy nằm trên bệ có không khí, ở bệ 2 của C16–17, bệ 3 của C19 và bệ 1 của C18, C20, C23, C29, C30.
- Từ C04, người chơi có một lượt nâng miễn phí. Dùng xong, thắng ba phòng khác nhau từ C04 để nạp lại. Chỉ giữ được một lượt. Từ C06, người lớn đủ điều kiện có thể chọn **Use free charge**, **Video ad · Save charge** để dành lượt miễn phí hoặc **Keep basic boost**. Khi đã dùng lượt miễn phí, chọn **Watch video ad** nếu có video hoặc giữ trợ lực cơ bản.
- Video booster đầu tiên trong 24 giờ qua có thể mở dù vừa có quảng cáo toàn màn khác. Sau đó cần 90 giây chơi chủ động từ lần toàn màn gần nhất. Mỗi vé chỉ mời một lần, tối đa 3 video booster mỗi phiên, 6 trong 24 giờ và 8 video thưởng mọi loại trong 24 giờ. [Chi tiết tám vị trí](../../../Verification/COghePetLife/AdLab/README.md).
- Mỗi lần đếm gắn với đúng bệ vừa đáp. Đổi bệ, trượt, bắt đầu kéo, tạm dừng, đưa game xuống nền hoặc đến vùng nguy hiểm đều ngắt đếm. Bệ đang chạy, bệ laser và nơi đang hụt oxy không mời xem. Cờ hồi vị trí luôn dùng ngay.
- Sức mạnh bổ sung **5 lần báo điểm đáp**, chỉ trừ khi đã hiện dự báo và bật nhảy. Khiên thêm **3 lớp vàng**, tiêu trước 3 lớp xanh. Bình oxy giảm tiêu hao còn **1/4** tốc độ gốc, tương đương 20 giây ở sức bền tối thiểu. Lượt nâng cấp được lưu riêng theo vé. Retry giữ phần còn lại.
- Kiểm thử theo đường chạm thật trong [LifeBoostAdProof](../../../../Studies/PetLife/Assets/LifeBoostAdProof.cs). Các ca `early-booster-ads`, `spring-booster-ads`, `reserve-booster-ads`, `cargo-booster-ads`, `reactor-booster-ads`, `aim-booster-ads`, `booster-ads` và `oxygen-booster-ads` lần lượt kiểm tra C04, C06, C08–12 và C16.

### Kết quả kiểm thử bệ trợ lực

Bản Unity macOS chạy không đồ họa đã qua 8/8 ca trên. C04 xác nhận thao tác kéo hủy đồng hồ, sau khi buông cần đứng yên lại 3 giây. C06 và C10 mỗi ca phát một video sau xác nhận. C08 cho xem video booster đầu tiên ngay sau một lượt xen kẽ, kiểm tra vẫn giữ lượt nâng miễn phí và nhận đủ 5 dự báo. C09 kiểm tra gờ kính sau chốt vách. C11 hủy ngắm không tốn lượt, bật một lần còn 4/5 khi thử lại. C12 chặn một lần laser còn 2/3 lớp vàng sau Retry. C16 đo mức hao oxy còn 1/4 khi lặn sau Retry. Đối chiếu dữ liệu hình học C03–30 trong các scene Unity đã xuất cho thấy 115 vị trí tính cả điểm dự phòng và cờ đều tách khỏi bệ laser, chốt rẽ và các trợ lực khác. Phần đối chiếu này chỉ kiểm tra bố trí.

## Cách chơi

- **Sức mạnh**. Sau khi nhặt tia sét, kéo như cũ để nhảy ngắn. Kéo vượt vạch cũ để tăng tốc bật tối đa từ 3,4 lên 5,1 m/s. Áp dụng hệ số do ký sinh trùng sau khi tính lực. Hướng ngắm dự báo cùng vận tốc với cú thả. Vòng đỏ và vệt đỏ đi theo cơ thể thật. Điểm dự phòng chỉ hiện nếu bỏ qua lần đầu.
- **Khiên**. Ba lớp xanh, mất một lớp khi chặn bọ, cú cắn hoặc laser. Chạm bọ đã bị chặn sẽ không mất thêm khiên. Cá lùi lại trước khi có thể cắn tiếp. Laser bắt đầu tính 3 giây khi chạm mặt trên, dừng khi rời bệ, bắn một lần cho mỗi lần đáp. Hết khiên, laser kết thúc lượt và chờ bấm Retry miễn phí. Khiên không thay bình oxy, không giải nhiệt. Nếu thiếu lớp, nhặt khiên dự phòng để nạp lại đến ba.
- **Oxy**. Bình nằm trên cung bật đầu tiên ở tám phòng nước. Tốc độ tiêu thụ khi ngập giảm một nửa. Ở sức bền tối thiểu, thời gian lặn liên tục từ 5 thành 10 giây. Túi khí vẫn cho phép nghỉ. C18, C23, C29, C30 dâng nước sau khi mở chốt, có trần độ cao. C20 giữ bè theo van.
- **Checkpoint**. Đáp đúng lên bệ cờ của tuyến đã mở để kích hoạt. Giữ nút bên phải đủ 2 giây để bay về. Thả sớm, kéo ra khỏi nút hoặc chuyển ứng dụng sẽ hủy thao tác giữ. Nguy hiểm vẫn chạy khi đang giữ. Khi đã bay, tạm dừng tính va chạm, dùng đủ 32 hạt lúc hạ xuống. Chốt, sao, dữ liệu lượt, khiên và mực nước được giữ. Có thể gọi nhiều lần trong cùng lượt. Retry đặt lại các vật phẩm và bệ cờ.

## Bố trí bản cơ bản

C01–02 chỉ dạy điều khiển. C03 và C04 cho thử sức mạnh trên cung nảy. C05–08 đặt khiên ngay đường bật đầu để thử với bọ. C09–10 đặt sức mạnh trên tuyến đẩy thùng. Từ C11, số trong bảng là thứ tự chốt tính từ **1**, không phải thứ tự lượt nhảy. Hai số trong một ô là vị trí đầu và vị trí dự phòng. Với các tuyến rẽ, cờ luôn nằm trên đường chung.

| Phòng | Sức mạnh | Khiên | Oxy | Cờ | Bệ laser |
|---|---|---|---|---|---|
| C11 | 4, 8 | 2 | — | 11 | — |
| C12 | 5, 9 | 3 | — | 12 | 6 |
| C13 | 5, 10 | 3 | — | 12 | 7, 15 |
| C14 | 5, 11 | 1, 8 | — | 14 | 6, 15 |
| C15 | 6, 10 | 3, 13 | — | 14 | 8, 15 |
| C16 | 3, 9 | 2 | Đầu màn | 16 | 11 |
| C17 | 2, 8 | 1, 11 | Đầu màn | 15 | 7, 18 |
| C18 | 7, 11 | 2, 12 | Đầu màn | 17 | 10, 18 |
| C19 | 3, 12 | 2, 10 | Đầu màn | 18 | 9, 19 |
| C20 | 3, 14 | 2, 16 | Đầu màn | 19 | 15, 18 |
| C21 | 4, 13 | 2, 16 | — | 20 | 9, 17, 24 |
| C22 | 4, 13 | 2, 16 | — | 22 | 8, 19, 25 |
| C23 | 4, 15 | 3, 17 | Đầu màn | 22 | 8, 23, 26 |
| C24 | 4, 12 | 3, 16 | — | 23 | 8, 18, 25, 28 |
| C25 | 5, 14 | 3, 17 | — | 24 | 9, 19, 25, 29 |
| C26 | 4, 12 | 2, 14 | — | 24 | 8, 18, 26, 30 |
| C27 | 4, 13 | 2, 15 | — | 25 | 9, 19, 26, 30 |
| C28 | 3, 15 | 5, 19 | — | 26 | 9, 13, 21, 27, 32 |
| C29 | 4, 11 | 2, 18 | Đầu màn | 26 | 16, 22, 28, 32, 34 |
| C30 | 3, 9 | 5, 22 | Đầu màn | 28 | 7, 24, 26, 29, 31, 34 |

## Lưu và khôi phục

Phiên bản lưu 16 giữ sáu cờ nhặt và số lớp khiên trong cùng một byte của lượt Campaign. Khi mở dữ liệu v15, bỏ hiệu ứng cũ trong lượt đang dở, giữ vé, sao, kinh nghiệm, ký sinh trùng và bệ nghỉ. Tải lại phòng khởi tạo lại đồng hồ nước dâng. Bay về cờ trong cùng lượt giữ nguyên đồng hồ.
