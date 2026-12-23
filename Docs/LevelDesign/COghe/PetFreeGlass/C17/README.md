# COghe Pet Life · C17 · Cross Current

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế thử 1 · 23/12/2026 · Codex** · `coghe.pet.c17` · Campaign 17 · `Assets/Playable/COgheSlimeS117.unity` · `Room17.asset`.

Theo yêu cầu tự do chọn đường từ C11. Bỏ điểm nhảy tuần tự, đặt hai hướng dòng nước khác nhau giữa chốt ngược trên cao và chốt đáy. [Bố trí cũ · Deep Dive](../../PetFlood/C17/README.md) giữ để đối chiếu. [Quy tắc, nguồn và tiêu chí chung](../README.md) · [Bản vẽ gốc của phòng](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Tình trạng |
| --- | --- |
| Ý tưởng và bản vẽ | Đã mô tả tuyến thử bên dưới |
| Chơi được, đọc được, nghiệm thu | Đối chiếu [biên bản thử](../../../../Verification/PetFreeGlass/README.md). Chưa kết luận cảm giác chơi hoặc hiệu năng điện thoại. |

## 2. Mục tiêu và nhịp chơi

Áp dụng tư thế treo C13 và cách lấy lại đà sau khi lặn ở C16. Dồn lực ngược dòng là lựa chọn có giá, đôi khi cách nhanh hơn là đi trên mặt nước trước.

Không hiện thứ tự chốt. Cần thử với chỉ số tối thiểu đủ vào phòng, bỏ qua mọi trợ lực. Thắng và quyền chơi C18 theo tiến trình Pet Life.

## 3. Sơ đồ chính diện v1 và điều khiển

Vào trận từ bệ phải. A bám dưới bệ giữa, B sát sàn trái. Vách trơn chia dòng, cá ở nửa dưới bên phải.

```text
───────────────────────────────────────────────────
│                                                 │
│                                                 │
│                                                 │
│                                                 │
│                                    *            │
│     ━━━━R━━━━━                                  │
E                                                 │
│                                                 │
│                    ════════P═════               │
│                           A            ━━O━━S━K━│
│         *     ░                                 │
│~~~~~~~~~~~~~~~░~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~│
│               ░      *                          │
│               ░          →     →     →          │
│        ←   ←    ←                     f         │
──────B────────────────────────────────────────────
```

`S` là điểm vào. `E` là lỗ cuối. A và B là chốt độc lập. `━` kính, `═` bệ bám được cả mặt dưới, `░` phủ trơn, `~` mặt nước, `*` sao, `P` tăng lực, `K` khiên, `O` bình oxy, `R` điểm hồi, `f` cá. Mũi tên chỉ hướng lực môi trường.

Phác thảo tương đối, không đo khoảng hở bằng số ký tự. Kính không phủ trên vách và trần đều bám được. Kéo ngược hướng muốn bật rồi thả. Camera theo thân, giữ khung lúc ngắm. Hộp khóa xoay.

## 4. Tuyến thử và phục hồi

| Cú đánh hoặc nhóm thao tác | Phản hồi mong đợi | Khi lỡ đà |
| --- | --- | --- |
| Tiếp cận A từ phía dưới mép phải | Thân bám ngược, đầu có thể hạ xuống nước mà không rời chốt | Rơi về phía cá thì bơi ra hoặc lên ngay |
| Cắt qua đỉnh vách trơn và lặn vào nhánh trái | Dòng trái đỡ cú lặn về B, hai chốt mở E | Chậm đà ở nửa phải thì ngoi lên trước khi quay lại |
| Từ đáy bên trái phóng lên vách hoặc bệ nghỉ gần E | Rời mặt nước rồi mới chỉnh cú phóng cuối | Nếu thiếu hơi, nổi lên mặt nước để thử lại |

**Đường khác cần thử.** Đi đường cao để chạm B trước, rồi lấy A từ bên trái, tránh dòng ngược và bầy cá bên phải.

**Tình huống dễ kẹt.** Chủ động rơi sai phía dải trơn, nán ở vùng cá và thử thoát. Ghi nhận nguy cơ người chơi mắc kẹt ở chân vách hoặc bị cắn ngoài vùng cảnh báo.

Thoát qua E sau khi chốt đủ và toàn bộ cơ thể qua lỗ. Không có cắt, chia hay cổng chuyển. Hết hơi thì chờ màn báo ngạt và chọn Retry.

## 5. Cơ quan và trạng thái

| Cơ quan | Tác động | Thay đổi cần quan sát |
| --- | --- | --- |
| Hai dòng ngược chiều và cá | Dòng trái đẩy về B. Dòng phải cản hướng bơi từ S tới B | Quay lên mặt nước để rời dòng, sau đó quay lại từ góc khác |
| A và B → E | Bám đúng mặt chốt | Chạm lặp giữ nguyên. Đủ chốt thì cửa cuối giữ mở. |

Lượt mới đặt lại trạng thái. Tải lại lượt đang chơi dùng [quy ước lưu của chương](../README.md). Lực và va chạm dùng chung giữa các phòng, độc lập với tuyến thử.

## 6. Phản hồi hình ảnh và âm thanh

Bọt hướng khác nhau ở hai phía, không dùng một hiệu ứng phủ cả đáy. Chốt dưới bệ giữa phải phân biệt được với điểm nhận trợ lực trên bệ. Thử âm tiếp xúc và âm xác nhận chốt tách biệt, kể cả khi cơ thể có nhiều điểm tì cùng lúc.

## 7. Độ khó và chi phí dự kiến

- **Lựa chọn và độ chính xác.** Cân nhắc đi trên cao hay bơi sát đáy. Dấu hiệu hiểu bài là biết né dòng chứ không chỉ kéo mạnh hơn.
- **Đoạn nên đo.** Đụng mép nước sát chốt ngược khi cá cảnh báo, dòng chảy và thân biến dạng cùng lúc. Theo dõi thời gian vật lý, vẽ lớp kính và cấp phát bộ nhớ. Chưa gán ngân sách riêng cho phòng.

## 8. Chơi thử và hồi quy

Chạy hai phương án ở mục 4 bằng thao tác thật, rồi thử lại sau khi chạm sai mặt, tạm dừng giữa cú phóng và tải lại khi vừa bật chốt. Theo dõi tuyến C16 → C17 → C18. [Ma trận thử chung](../README.md).

## 9. Hiệu năng trên thiết bị

Cần số liệu trên thiết bị thật cho tình huống ở mục 7. Kết quả điều khiển trong bản chạy tự động không cho biết FPS của điện thoại.

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/16`. Kiểm tra hồ sơ cũ không biến số bệ thành các chốt đã mở, chơi lại không cấp trùng thưởng. Ghi phiên bản build, lượt qua và lỗi còn mở tại [biên bản kiểm chứng](../../../../Verification/PetFreeGlass/README.md). Hồ sơ này mô tả ý đồ thiết kế.
