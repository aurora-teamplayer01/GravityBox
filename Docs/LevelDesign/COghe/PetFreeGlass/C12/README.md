# COghe Pet Life · C12 · Jet Stream

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế thử 1 · 23/12/2026 · Codex** · `coghe.pet.c12` · Campaign 12 · `Assets/Playable/COgheSlimeS112.unity` · `Room12.asset`.

Theo yêu cầu tự do chọn đường từ C11. Hai luồng gió cắt góc thay cho việc đổi liên tục giữa các tường theo thứ tự. [Bố trí cũ · Switch Sides](../../PetFlood/C12/README.md) giữ để đối chiếu. [Quy tắc, nguồn và tiêu chí chung](../README.md) · [Bản vẽ gốc của phòng](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Tình trạng |
| --- | --- |
| Ý tưởng và bản vẽ | Đã mô tả tuyến thử bên dưới |
| Chơi được, đọc được, nghiệm thu | Đối chiếu [biên bản thử](../../../../Verification/PetFreeGlass/README.md). Chưa kết luận cảm giác chơi hoặc hiệu năng điện thoại. |

## 2. Mục tiêu và nhịp chơi

Đưa người chơi từ lướt ngang C11 sang chuyển đà trong không khí. Cú bật từ phải có thể vừa vọt qua vách trơn vừa bẻ trái trên cao. C13 sẽ cần đổi hướng ngay khi đang treo dưới bệ.

Không hiện thứ tự chốt. Cần thử với chỉ số tối thiểu đủ vào phòng, bỏ qua mọi trợ lực. Thắng và quyền chơi C13 theo tiến trình Pet Life.

## 3. Sơ đồ chính diện v1 và điều khiển

Cột gió bên phải vượt tấm ngăn dựng từ sàn, lớp gió cao thổi sang trái. Chốt A nằm ngang bệ nghỉ trái, B ở mặt trên bệ giữa.

```text
───────────────────────────────────────────────────
│                                                 │
│                                                 │
│                                                 │
│           *      ←       ←      ←               │
│                                                 │
E                                        ↑        │
│                   ━━━━━B━━━━                    │
│                                       *         │
│                                                 │
│                                        ↑        │
│                                 ░               │
A        ━━━━━━━━R━━━━━━      *   ░               │
│                                 ░               │
│                                 ░      ↑        │
│                                 ░          S    │
───────────!───────────────────────────K───────────
```

`S` là điểm vào. `E` là lỗ cuối. A và B là chốt độc lập. `━` kính, `░` phủ trơn, `*` sao, `K` khiên, `R` điểm hồi, `!` laser. Mũi tên chỉ hướng lực môi trường.

Phác thảo tương đối, không đo khoảng hở bằng số ký tự. Kính không phủ trên vách và trần đều bám được. Kéo ngược hướng muốn bật rồi thả. Camera theo thân, giữ khung lúc ngắm. Hộp khóa xoay.

## 4. Tuyến thử và phục hồi

| Cú đánh hoặc nhóm thao tác | Phản hồi mong đợi | Khi lỡ đà |
| --- | --- | --- |
| Bật lên theo cột gió bên phải | Thân vượt mép trơn, tới vùng gió trái | Bám tường phải để thay góc nếu chưa đủ cao |
| Rơi xuống B, bật tiếp về A | B rồi A sáng, lỗ E mở ở cao hơn A | Lướt quá B vẫn có thể lấy A trước |
| Từ bệ trái hoặc vách bắn chéo lên E | Cửa vẫn mở khi rời chốt cuối | Đừng chờ lâu trên dải laser dưới thấp |

**Đường khác cần thử.** Cưỡi cả hai luồng sang vách trái, chạm A trước, quay về B rồi trở lại cửa.

**Tình huống dễ kẹt.** Bỏ lỡ B và rơi sát dải laser. Thử rời dải ngay, quay lên bằng bệ nghỉ hoặc vách. Kiểm hồi phục sau lần bắn quá cao.

Thoát qua E sau khi chốt đủ và toàn bộ cơ thể qua lỗ. Không có cắt, chia hay cổng chuyển.

## 5. Cơ quan và trạng thái

| Cơ quan | Tác động | Thay đổi cần quan sát |
| --- | --- | --- |
| Cột gió và luồng trên cao | Lực đứng nâng qua vách rồi lực ngang kéo trái | Hai vùng hoạt động độc lập, không yêu cầu chạm A hay B |
| A và B → E | Bám đúng mặt chốt | Chạm lặp giữ nguyên. Đủ chốt thì cửa cuối giữ mở. |

Lượt mới đặt lại trạng thái. Tải lại lượt đang chơi dùng [quy ước lưu của chương](../README.md). Lực và va chạm dùng chung giữa các phòng, độc lập với tuyến thử.

## 6. Phản hồi hình ảnh và âm thanh

Phân biệt hai hướng bằng chuyển động của luồng, tránh để vệt gió trên lẫn với đường ngắm. Từ mặt B phải đọc được hướng vách trái. Thử âm tiếp xúc và âm xác nhận chốt tách biệt, kể cả khi cơ thể có nhiều điểm tì cùng lúc.

## 7. Độ khó và chi phí dự kiến

- **Lựa chọn và độ chính xác.** Cần chọn lúc rời cột và quyết định có hãm trên vách. Thử bỏ qua khiên, tránh laser thay vì cố vượt nhanh.
- **Đoạn nên đo.** Đổi hướng gần hai vùng gió, camera leo cao và phần tử báo laser ở phía dưới. Theo dõi thời gian vật lý, vẽ lớp kính và cấp phát bộ nhớ. Chưa gán ngân sách riêng cho phòng.

## 8. Chơi thử và hồi quy

Chạy hai phương án ở mục 4 bằng thao tác thật, rồi thử lại sau khi chạm sai mặt, tạm dừng giữa cú phóng và tải lại khi vừa bật chốt. Theo dõi tuyến C11 → C12 → C13. [Ma trận thử chung](../README.md).

## 9. Hiệu năng trên thiết bị

Cần số liệu trên thiết bị thật cho tình huống ở mục 7. Kết quả điều khiển trong bản chạy tự động không cho biết FPS của điện thoại.

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/11`. Kiểm tra hồ sơ cũ không biến số bệ thành các chốt đã mở, chơi lại không cấp trùng thưởng. Ghi phiên bản build, lượt qua và lỗi còn mở tại [biên bản kiểm chứng](../../../../Verification/PetFreeGlass/README.md). Hồ sơ này mô tả ý đồ thiết kế.
