# COghe Pet Life · C15 · Thin Ice

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế thử 1 · 23/12/2026 · Codex** · `coghe.pet.c15` · Campaign 15 · `Assets/Playable/COgheSlimeS115.unity` · `Room15.asset`.

Theo yêu cầu tự do chọn đường từ C11. Mở lối dưới tường bằng va chạm thay cho đổi chiều đường ray. Phần kính cố định trên vách vẫn còn sau khi vỡ. [Bố trí cũ · Reverse Rail](../../PetFlood/C15/README.md) giữ để đối chiếu. [Quy tắc, nguồn và tiêu chí chung](../README.md) · [Bản vẽ gốc của phòng](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Tình trạng |
| --- | --- |
| Ý tưởng và bản vẽ | Đã mô tả tuyến thử bên dưới |
| Chơi được, đọc được, nghiệm thu | Đối chiếu [biên bản thử](../../../../Verification/PetFreeGlass/README.md). Chưa kết luận cảm giác chơi hoặc hiệu năng điện thoại. |

## 2. Mục tiêu và nhịp chơi

C14 dùng va chạm để đổi hướng. C15 cho người chơi tự biến đổi đường đi bằng lực va. C16 tiếp tục khai thác đường tắt gần sàn trong nước.

Không hiện thứ tự chốt. Cần thử với chỉ số tối thiểu đủ vào phòng, bỏ qua mọi trợ lực. Thắng và quyền chơi C16 theo tiến trình Pet Life.

## 3. Sơ đồ chính diện v1 và điều khiển

Vách bên trái gồm chân dễ vỡ và nắp kính. B ở bụng bệ giữa. A sau khe trơn bên phải, dưới cột gió. Lỗ ra trên vách trái.

```text
───────────────────────────────────────────────────
│                                                 │
│                                                 │
│                                                 │
│            *                                    │
E                    ━━━━R━━━━              *     │
│               █                                 │
│               █                         ↑       │
│               █                                 │
│               █                                 │
│               █                         ↑       │
│               █       ═══════════  ░            │
│               ×            B       ░            │
│               ×                    ░    ↑       A
│               ×                    ░            │
│   S           ×                    *            │
────────P──────────────────────────────────────────
```

`S` là điểm vào. `E` là lỗ cuối. A và B là chốt độc lập. `━` kính, `█` vách kính, `═` bệ bám được cả mặt dưới, `░` phủ trơn, `×` kính giòn, `*` sao, `P` tăng lực, `R` điểm hồi. Mũi tên chỉ hướng lực môi trường.

Phác thảo tương đối, không đo khoảng hở bằng số ký tự. Kính không phủ trên vách và trần đều bám được. Kéo ngược hướng muốn bật rồi thả. Camera theo thân, giữ khung lúc ngắm. Hộp khóa xoay.

## 4. Tuyến thử và phục hồi

| Cú đánh hoặc nhóm thao tác | Phản hồi mong đợi | Khi lỡ đà |
| --- | --- | --- |
| Phóng ngang vào phần chân vách, lấy đà và đâm lần nữa | Vết nứt còn sau cú đầu. Cú đủ lực thứ hai mở lối | Va sượt không tính, lấy lại góc gần vuông mặt |
| Qua lối vừa mở, phóng từ dưới lên B rồi đi qua khe tới A | Hai chốt sáng, cửa bên trái mở | Nếu lỡ vọt lên cột gió có thể quay xuống từ bên phải |
| Dùng cột gió lên cao và đổi hướng từ bệ nghỉ về E | Qua trên phần kính còn nguyên | Rơi xuống vẫn còn lối dưới đã phá |

**Đường khác cần thử.** Thử vòng trên qua kính cố định mà không phá vách. Nếu đã có trợ lực, so sánh cú đâm đủ lực phá ngay với hai cú thường.

**Tình huống dễ kẹt.** Rời vách sau cú nứt, chạm vách nhiều hạt cùng lúc và tải lại giữa hai cú. Kiểm tấm đã vỡ không còn va chạm vô hình.

Thoát qua E sau khi chốt đủ và toàn bộ cơ thể qua lỗ. Không có cắt, chia hay cổng chuyển.

## 5. Cơ quan và trạng thái

| Cơ quan | Tác động | Thay đổi cần quan sát |
| --- | --- | --- |
| Vách giòn có nắp kính | Va đủ lực tạo nứt rồi vỡ, trợ lực phá ngay khi đạt ngưỡng va | Chỉ collider chân vách bị tắt. Nắp vẫn đỡ thân |
| A và B → E | Bám đúng mặt chốt | Chạm lặp giữ nguyên. Đủ chốt thì cửa cuối giữ mở. |

Lượt mới đặt lại trạng thái. Tải lại lượt đang chơi dùng [quy ước lưu của chương](../README.md). Lực và va chạm dùng chung giữa các phòng, độc lập với tuyến thử.

## 6. Phản hồi hình ảnh và âm thanh

Vết nứt bắt đầu ở điểm đâm. Hướng mảnh văng theo cú va, tránh khiến người chơi nhầm mảnh vỡ là bệ bám. Thử âm tiếp xúc và âm xác nhận chốt tách biệt, kể cả khi cơ thể có nhiều điểm tì cùng lúc.

## 7. Độ khó và chi phí dự kiến

- **Lựa chọn và độ chính xác.** Đọc được phần vỡ được và phần không vỡ, sau đó chọn đi thấp hay vòng cao khi quay về.
- **Đoạn nên đo.** Lúc vách vỡ, nhiều hạt qua mặt vừa mở, mảnh kính và đuôi sáng cùng khung hình. Theo dõi thời gian vật lý, vẽ lớp kính và cấp phát bộ nhớ. Chưa gán ngân sách riêng cho phòng.

## 8. Chơi thử và hồi quy

Chạy hai phương án ở mục 4 bằng thao tác thật, rồi thử lại sau khi chạm sai mặt, tạm dừng giữa cú phóng và tải lại khi vừa bật chốt. Theo dõi tuyến C14 → C15 → C16. [Ma trận thử chung](../README.md).

## 9. Hiệu năng trên thiết bị

Cần số liệu trên thiết bị thật cho tình huống ở mục 7. Kết quả điều khiển trong bản chạy tự động không cho biết FPS của điện thoại.

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/14`. Kiểm tra hồ sơ cũ không biến số bệ thành các chốt đã mở, chơi lại không cấp trùng thưởng. Ghi phiên bản build, lượt qua và lỗi còn mở tại [biên bản kiểm chứng](../../../../Verification/PetFreeGlass/README.md). Hồ sơ này mô tả ý đồ thiết kế.
