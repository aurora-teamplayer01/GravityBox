# COghe Pet Life · C19 · Ricochet

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế thử 1 · 23/12/2026 · Codex** · `coghe.pet.c19` · Campaign 19 · `Assets/Playable/COgheSlimeS119.unity` · `Room19.asset`.

Theo yêu cầu tự do chọn đường từ C11. Chuyển từ hút nước sang tổ hợp ba vách đàn hồi, một tấm dễ vỡ và ba mặt kích hoạt khác nhau. [Bố trí cũ · Siphon](../../PetFlood/C19/README.md) giữ để đối chiếu. [Quy tắc, nguồn và tiêu chí chung](../README.md) · [Bản vẽ gốc của phòng](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Tình trạng |
| --- | --- |
| Ý tưởng và bản vẽ | Đã mô tả tuyến thử bên dưới |
| Chơi được, đọc được, nghiệm thu | Đối chiếu [biên bản thử](../../../../Verification/PetFreeGlass/README.md). Chưa kết luận cảm giác chơi hoặc hiệu năng điện thoại. |

## 2. Mục tiêu và nhịp chơi

Nâng bài C14 bằng một vách lệch nữa. Người chơi tự chọn đường nảy nhanh hoặc đi vòng, rồi áp dụng kiến thức về nứt vỡ ở C15. C20 sẽ đặt lại bài toán chọn đường trong nước.

Không hiện thứ tự chốt. Cần thử với chỉ số tối thiểu đủ vào phòng, bỏ qua mọi trợ lực. Thắng và quyền chơi C20 theo tiến trình Pet Life.

## 3. Sơ đồ chính diện v1 và điều khiển

Hẻm nảy ở trái có gió nâng. A dưới bệ cao trái, B ở kính phải dưới bệ cao, C nằm trên bệ phải. Vách có nắp kính chia đôi phần đáy bên phải.

```text
───────────────────────────E───────────────────────
│                                                 │
│      *                                          │
│                     ◆                           │
│                     ◆                           │
│ ═════════      ↑    ◆                           │
│     A           *   ◆               ════C═════  │
│           ◆         ◆                           │
│           ◆         ◆◆             █            │
│           ◆    ↑     ◆             █  +         │
│           ◆        ◆◆              █            │
│           ◆        ◆      ━━━━R━━━━━            │
│           ◆        ◆               ×            B
│                ↑  ◆◆               ×            │
│                   ◆              * ×            │
│    S                               ×       b    │
─────────P──────────────────K──────────────────────
```

`S` là điểm vào. `E` là lỗ cuối. A, B và C là chốt độc lập. `━` kính, `█` vách kính, `═` bệ bám được cả mặt dưới, `◆` mặt nảy, `×` kính giòn, `*` sao, `P` tăng lực, `K` khiên, `R` điểm hồi, `b` ký sinh, `+` thuốc. Mũi tên chỉ hướng lực môi trường.

Phác thảo tương đối, không đo khoảng hở bằng số ký tự. Kính không phủ trên vách và trần đều bám được. Kéo ngược hướng muốn bật rồi thả. Camera theo thân, giữ khung lúc ngắm. Hộp khóa xoay.

## 4. Tuyến thử và phục hồi

| Cú đánh hoặc nhóm thao tác | Phản hồi mong đợi | Khi lỡ đà |
| --- | --- | --- |
| Nhắm mặt nghiêng dưới để vào khe nảy, bật tới bụng bệ trái A | Đổi hướng khi đập vách, A sáng khi bám đúng mặt | Nảy ra ngoài thì dùng kính trái để leo, tránh cố điều khiển khi đang bay |
| Chọn phá vách thấp hoặc vòng qua nắp để tới B | B sáng ở vách phải, chạm đỉnh tường không làm vỡ chân vách | Rơi sát sinh vật bám thì tránh hoặc tìm viên thuốc trước khi bật tiếp |
| Bám lên bệ cao lấy C rồi đổi hướng về E trên trần | Đủ ba chốt, lỗ ở giữa trần mở | Nếu thiếu đà để tới E, thử từ cạnh bệ hoặc kính trần |

**Đường khác cần thử.** Tìm đường lấy C và B từ trên trước khi quay về A. So cách vòng qua tường với dùng trợ lực đâm chân tường.

**Tình huống dễ kẹt.** Bắn dọc mép tường đàn hồi, cố rơi vào góc giữa nắp và bệ. Sau khi phá vách, đi ngược lại qua cùng đường. Kiểm hạt rơi sau và điều khiển khi dính ký sinh.

Thoát qua E sau khi chốt đủ và toàn bộ cơ thể qua lỗ. Không có cắt, chia hay cổng chuyển.

## 5. Cơ quan và trạng thái

| Cơ quan | Tác động | Thay đổi cần quan sát |
| --- | --- | --- |
| Ba vách đàn hồi, gió và kính giòn | Giữ đà dọc mặt trong hẻm. Chân tấm giòn đổi hình học khi vỡ | Mỗi lượt thả bắt đầu chuỗi nảy mới, vết nứt không mất khi đổi hướng |
| A, B và C → E | Bám đúng mặt chốt | Chạm lặp giữ nguyên. Đủ chốt thì cửa cuối giữ mở. |

Lượt mới đặt lại trạng thái. Tải lại lượt đang chơi dùng [quy ước lưu của chương](../README.md). Lực và va chạm dùng chung giữa các phòng, độc lập với tuyến thử.

## 6. Phản hồi hình ảnh và âm thanh

Không nhầm màu mặt nảy với vách giòn. Từ xa vẫn phải phân biệt được chốt dưới ở bên trái với chốt trên ở bên phải. Thử âm tiếp xúc và âm xác nhận chốt tách biệt, kể cả khi cơ thể có nhiều điểm tì cùng lúc.

## 7. Độ khó và chi phí dự kiến

- **Lựa chọn và độ chính xác.** Ba chốt có sáu thứ tự cần thăm dò. Chọn mặt để tạo đà và hướng thoát hẻm có giá trị hơn việc thêm nhiều bậc.
- **Đoạn nên đo.** Chuỗi va liên tiếp gần camera, vỡ kính, sinh vật bám và hiệu ứng trợ lực. Theo dõi thời gian vật lý, vẽ lớp kính và cấp phát bộ nhớ. Chưa gán ngân sách riêng cho phòng.

## 8. Chơi thử và hồi quy

Chạy hai phương án ở mục 4 bằng thao tác thật, rồi thử lại sau khi chạm sai mặt, tạm dừng giữa cú phóng và tải lại khi vừa bật chốt. Theo dõi tuyến C18 → C19 → C20. [Ma trận thử chung](../README.md).

## 9. Hiệu năng trên thiết bị

Cần số liệu trên thiết bị thật cho tình huống ở mục 7. Kết quả điều khiển trong bản chạy tự động không cho biết FPS của điện thoại.

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/18`. Kiểm tra hồ sơ cũ không biến số bệ thành các chốt đã mở, chơi lại không cấp trùng thưởng. Ghi phiên bản build, lượt qua và lỗi còn mở tại [biên bản kiểm chứng](../../../../Verification/PetFreeGlass/README.md). Hồ sơ này mô tả ý đồ thiết kế.
