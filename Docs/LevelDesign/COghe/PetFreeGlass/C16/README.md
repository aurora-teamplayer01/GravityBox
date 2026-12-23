# COghe Pet Life · C16 · Dive Bell

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế thử 1 · 23/12/2026 · Codex** · `coghe.pet.c16` · Campaign 16 · `Assets/Playable/COgheSlimeS116.unity` · `Room16.asset`.

Theo yêu cầu tự do chọn đường từ C11. Thay tuyến các trạm thở nối tiếp bằng hai mặt cần chạm ở hai môi trường. [Bố trí cũ · Air Pocket](../../PetFlood/C16/README.md) giữ để đối chiếu. [Quy tắc, nguồn và tiêu chí chung](../README.md) · [Bản vẽ gốc của phòng](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Tình trạng |
| --- | --- |
| Ý tưởng và bản vẽ | Đã mô tả tuyến thử bên dưới |
| Chơi được, đọc được, nghiệm thu | Đối chiếu [biên bản thử](../../../../Verification/PetFreeGlass/README.md). Chưa kết luận cảm giác chơi hoặc hiệu năng điện thoại. |

## 2. Mục tiêu và nhịp chơi

Vận dụng cú xuyên khe từ C11 ở môi trường có lực cản. Sau khi tì xuống A, người chơi có dịp lao khỏi mặt nước vào cột gió, chuẩn bị cho dòng đối chiều ở C17.

Không hiện thứ tự chốt. Cần thử với chỉ số tối thiểu đủ vào phòng, bỏ qua mọi trợ lực. Thắng và quyền chơi C17 theo tiến trình Pet Life.

## 3. Sơ đồ chính diện v1 và điều khiển

Bệ trái khởi đầu nhô trên mặt nước. Chân vách trơn chìm, A ở đáy bên kia khe, B trên vách trái. E cao bên phải.

```text
───────────────────────────────────────────────────
│                                                 │
│                                                 │
│                                                 │
│                        ↑                        │
B                        *                        │
│                                                 E
│                        ↑                        │
│                                                 │
│                  ░                              │
│   S              ░     ↑                        │
│━━━━━━━O━━        ░         ━━━━━━R━━━━━         │
│~~~~~~~~~~~~~~~~~~░~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~│
│                  ░                              │
│                → ░  →    →                 *    │
│                  *                              │
───────────────────────────A───────────────────────
```

`S` là điểm vào. `E` là lỗ cuối. A và B là chốt độc lập. `━` kính, `░` phủ trơn, `~` mặt nước, `*` sao, `O` bình oxy, `R` điểm hồi. Mũi tên chỉ hướng lực môi trường.

Phác thảo tương đối, không đo khoảng hở bằng số ký tự. Kính không phủ trên vách và trần đều bám được. Kéo ngược hướng muốn bật rồi thả. Camera theo thân, giữ khung lúc ngắm. Hộp khóa xoay.

## 4. Tuyến thử và phục hồi

| Cú đánh hoặc nhóm thao tác | Phản hồi mong đợi | Khi lỡ đà |
| --- | --- | --- |
| Từ bệ trái hạ thân xuống nước và hướng về khe | Đà phóng ngắn lại, dòng nước hướng về đáy phải | Lỡ bám dưới bệ thì quay ra mép, lên mặt nước lấy hơi |
| Ép xuống A rồi bật lên cột gió và vòng về B | Đủ hai chốt, lỗ bên phải mở | Trồi lên trước A thì lấy B trước khi lặn lại |
| Dùng các bệ phía trên mặt nước để chuyển về E | Lỗ vẫn sáng sau khi chạm nước lần nữa | Về bệ nghỉ phải nếu thiếu lực |

**Đường khác cần thử.** Chạm B từ vách trái trước, vòng qua đỉnh vách trơn rồi lặn xuống A từ bên phải. Thử cả hai hướng không bình khí.

**Tình huống dễ kẹt.** Trượt quá A, ngược dòng về chốt, thở ở mặt nước trước khi thử lại. Để cạn hơi một lần và kiểm thao tác Retry.

Thoát qua E sau khi chốt đủ và toàn bộ cơ thể qua lỗ. Không có cắt, chia hay cổng chuyển. Hết hơi thì chờ màn báo ngạt và chọn Retry.

## 5. Cơ quan và trạng thái

| Cơ quan | Tác động | Thay đổi cần quan sát |
| --- | --- | --- |
| Dòng nước đẩy ngang và cột gió | Lực cản và lực nổi chỉ trong nước, cột khí nâng phía trên | Đi qua mặt nước phải đổi gia tốc theo từng phần thân |
| A và B → E | Bám đúng mặt chốt | Chạm lặp giữ nguyên. Đủ chốt thì cửa cuối giữ mở. |

Lượt mới đặt lại trạng thái. Tải lại lượt đang chơi dùng [quy ước lưu của chương](../README.md). Lực và va chạm dùng chung giữa các phòng, độc lập với tuyến thử.

## 6. Phản hồi hình ảnh và âm thanh

Mặt nước tách rõ vùng bơi và cột gió. Dễ nhận ra chốt sát đáy giữa hiệu ứng bọt, không che thời lượng hơi. Thử âm tiếp xúc và âm xác nhận chốt tách biệt, kể cả khi cơ thể có nhiều điểm tì cùng lúc.

## 7. Độ khó và chi phí dự kiến

- **Lựa chọn và độ chính xác.** Căn góc khác nhau trong không khí và dưới nước. Độ khó nằm ở chọn bên lặn, không yêu cầu bám từng trạm.
- **Đoạn nên đo.** Thân chạm mặt nước trong khi một phần ở trong gió, dòng chảy và lớp kính phủ lên nhau. Theo dõi thời gian vật lý, vẽ lớp kính và cấp phát bộ nhớ. Chưa gán ngân sách riêng cho phòng.

## 8. Chơi thử và hồi quy

Chạy hai phương án ở mục 4 bằng thao tác thật, rồi thử lại sau khi chạm sai mặt, tạm dừng giữa cú phóng và tải lại khi vừa bật chốt. Theo dõi tuyến C15 → C16 → C17. [Ma trận thử chung](../README.md).

## 9. Hiệu năng trên thiết bị

Cần số liệu trên thiết bị thật cho tình huống ở mục 7. Kết quả điều khiển trong bản chạy tự động không cho biết FPS của điện thoại.

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/15`. Kiểm tra hồ sơ cũ không biến số bệ thành các chốt đã mở, chơi lại không cấp trùng thưởng. Ghi phiên bản build, lượt qua và lỗi còn mở tại [biên bản kiểm chứng](../../../../Verification/PetFreeGlass/README.md). Hồ sơ này mô tả ý đồ thiết kế.
