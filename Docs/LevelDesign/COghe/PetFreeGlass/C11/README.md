# COghe Pet Life · C11 · Low Road

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế thử 1 · 23/12/2026 · Codex** · `coghe.pet.c11` · Campaign 11 · `Assets/Playable/COgheSlimeS111.unity` · `Room11.asset`.

Theo yêu cầu tự do chọn đường từ C11. Hai khe hẹp cắt ngang đường tới vách phải thay cho chuỗi dải bám hẹn giờ. [Bố trí cũ · Last Grip](../../PetFlood/C11/README.md) giữ để đối chiếu. [Quy tắc, nguồn và tiêu chí chung](../README.md) · [Bản vẽ gốc của phòng](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Tình trạng |
| --- | --- |
| Ý tưởng và bản vẽ | Đã mô tả tuyến thử bên dưới |
| Chơi được, đọc được, nghiệm thu | Đối chiếu [biên bản thử](../../../../Verification/PetFreeGlass/README.md). Chưa kết luận cảm giác chơi hoặc hiệu năng điện thoại. |

## 2. Mục tiêu và nhịp chơi

Mở chương bằng một cú lướt sát sàn. Người chơi thử dùng đà và cơ thể mềm đã quen từ C02, lần này còn được gió đẩy qua khe thứ hai. C12 sẽ xoay bài toán gió sang phương đứng.

Không hiện thứ tự chốt. Cần thử với chỉ số tối thiểu đủ vào phòng, bỏ qua mọi trợ lực. Thắng và quyền chơi C12 theo tiến trình Pet Life.

## 3. Sơ đồ chính diện v1 và điều khiển

Hai tấm phủ trơn treo thấp, chân tấm cách sàn ít hơn bề dày cả thân khi nghỉ. Chốt A dưới thấp ở vách phải, cửa ra cao ở vách trái. Bệ giữa cho lộ trình quay về.

```text
───────────────────────────────────────────────────
│                                                 │
│                                                 │
│                                                 │
│                                                 │
E                  *                              │
│             ━━━━━━━━━                           │
│                                                 │
│                                                 │
│           ░                                     │
│           ░            ░                        │
│           ░            ░          ━━━━━R━━━━━   │
│           ░            ░                        │
│           ░            ░                        A
│           ░            ░          *             │
│   S          →  *→   →                          │
─────────P─────────────────────────────────────────
```

`S` là điểm vào. `E` là lỗ cuối. A là chốt độc lập. `━` kính, `░` phủ trơn, `*` sao, `P` tăng lực, `R` điểm hồi. Mũi tên chỉ hướng lực môi trường.

Phác thảo tương đối, không đo khoảng hở bằng số ký tự. Kính không phủ trên vách và trần đều bám được. Kéo ngược hướng muốn bật rồi thả. Camera theo thân, giữ khung lúc ngắm. Hộp khóa xoay.

## 4. Tuyến thử và phục hồi

| Cú đánh hoặc nhóm thao tác | Phản hồi mong đợi | Khi lỡ đà |
| --- | --- | --- |
| Lấy đà gần sàn, thả chếch rất ít lên trên | Thân dẹt dưới mép đầu, vào luồng gió ngang | Chạm mép trơn thì trượt về kính để ngắm lại |
| Đi theo chiều gió tới phía phải rồi bám A | Chốt vách nhận lực, lỗ E bên trái mở | Đứng trên bệ R chưa đủ, cần chạm đúng mặt có chốt |
| Lấy cao từ bệ R, trở lại phía trên cặp vách để vào E | Rời A vẫn giữ chốt sáng | Thiếu độ cao thì dùng mặt trên bệ giữa để ngắm lại |

**Đường khác cần thử.** Qua đỉnh hai vách rồi hạ xuống A, trở về qua đường cao. So tốc độ và độ khó với cú lướt sát đáy ở lượt đi.

**Tình huống dễ kẹt.** Ép thân sát mép thứ hai, thử lấy đà lại từ sàn giữa hai vách. Kiểm cả trường hợp râu và đuôi còn trong khe.

Thoát qua E sau khi chốt đủ và toàn bộ cơ thể qua lỗ. Không có cắt, chia hay cổng chuyển.

## 5. Cơ quan và trạng thái

| Cơ quan | Tác động | Thay đổi cần quan sát |
| --- | --- | --- |
| Khe trơn kép và gió ngang | Gió thổi phải, hơi nâng, lực áp vào từng hạt trong luồng | Tấm trơn không giữ. Gió ngừng tác dụng khi rời vùng |
| A → E | Bám đúng mặt chốt | Chạm lặp giữ nguyên. Đủ chốt thì cửa cuối giữ mở. |

Lượt mới đặt lại trạng thái. Tải lại lượt đang chơi dùng [quy ước lưu của chương](../README.md). Lực và va chạm dùng chung giữa các phòng, độc lập với tuyến thử.

## 6. Phản hồi hình ảnh và âm thanh

Cần đọc ra khoảng sáng ở chân vách và thấy phía trước thân tăng tốc trước phần đuôi. Đừng để vệt gió che ngôi sao thấp. Thử âm tiếp xúc và âm xác nhận chốt tách biệt, kể cả khi cơ thể có nhiều điểm tì cùng lúc.

## 7. Độ khó và chi phí dự kiến

- **Lựa chọn và độ chính xác.** Góc phóng sát sàn hay lấy cao qua vách. Lỗi đầu tiên cần phân biệt là bật vào vách và kẹt thật.
- **Đoạn nên đo.** Thân ép trong khe thứ hai, nhiều tiếp xúc trong khi gió tác động lên một phần thân. Theo dõi thời gian vật lý, vẽ lớp kính và cấp phát bộ nhớ. Chưa gán ngân sách riêng cho phòng.

## 8. Chơi thử và hồi quy

Chạy hai phương án ở mục 4 bằng thao tác thật, rồi thử lại sau khi chạm sai mặt, tạm dừng giữa cú phóng và tải lại khi vừa bật chốt. Theo dõi tuyến C10 → C11 → C12. [Ma trận thử chung](../README.md).

## 9. Hiệu năng trên thiết bị

Cần số liệu trên thiết bị thật cho tình huống ở mục 7. Kết quả điều khiển trong bản chạy tự động không cho biết FPS của điện thoại.

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/10`. Kiểm tra hồ sơ cũ không biến số bệ thành các chốt đã mở, chơi lại không cấp trùng thưởng. Ghi phiên bản build, lượt qua và lỗi còn mở tại [biên bản kiểm chứng](../../../../Verification/PetFreeGlass/README.md). Hồ sơ này mô tả ý đồ thiết kế.
