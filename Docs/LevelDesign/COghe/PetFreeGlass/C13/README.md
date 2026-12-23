# COghe Pet Life · C13 · Underbelly

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế thử 1 · 23/12/2026 · Codex** · `coghe.pet.c13` · Campaign 13 · `Assets/Playable/COgheSlimeS113.unity` · `Room13.asset`.

Theo yêu cầu tự do chọn đường từ C11. Dùng hai chốt ở đáy bệ kính thay cho cần gọi thang nâng. [Bố trí cũ · Crane Lift](../../PetFlood/C13/README.md) giữ để đối chiếu. [Quy tắc, nguồn và tiêu chí chung](../README.md) · [Bản vẽ gốc của phòng](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Tình trạng |
| --- | --- |
| Ý tưởng và bản vẽ | Đã mô tả tuyến thử bên dưới |
| Chơi được, đọc được, nghiệm thu | Đối chiếu [biên bản thử](../../../../Verification/PetFreeGlass/README.md). Chưa kết luận cảm giác chơi hoặc hiệu năng điện thoại. |

## 2. Mục tiêu và nhịp chơi

Sau hai phòng dùng gió, trả quyền chọn góc cho người chơi. Một cú đánh vào mặt dưới vốn trông như hụt lại biến thành điểm phóng mới. C14 sẽ thử phản xạ trên mặt không bám.

Không hiện thứ tự chốt. Cần thử với chỉ số tối thiểu đủ vào phòng, bỏ qua mọi trợ lực. Thắng và quyền chơi C14 theo tiến trình Pet Life.

## 3. Sơ đồ chính diện v1 và điều khiển

Bệ trái thấp, bệ phải cao hơn, giữa hai bên có vách trơn. A và B đều phải được tiếp cận từ dưới. E nằm trên trần về bên trái.

```text
──────────E────────────────────────────────────────
│                                                 │
│                                                 │
│                                                 │
│                            *                    │
│                                                 │
│                               ═══════════════   │
│                                     B           │
│                                         *       │
│     ══════════════R═══                          │
│              A                                  │
│                           ░                     │
│                           ░         ━━━━━━━━━━  │
│        *                  ░                     │
│                           ░                     │
│                       S   ░                     │
───P───────────────────────────────────────────────
```

`S` là điểm vào. `E` là lỗ cuối. A và B là chốt độc lập. `━` kính, `═` bệ bám được cả mặt dưới, `░` phủ trơn, `*` sao, `P` tăng lực, `R` điểm hồi.

Phác thảo tương đối, không đo khoảng hở bằng số ký tự. Kính không phủ trên vách và trần đều bám được. Kéo ngược hướng muốn bật rồi thả. Camera theo thân, giữ khung lúc ngắm. Hộp khóa xoay.

## 4. Tuyến thử và phục hồi

| Cú đánh hoặc nhóm thao tác | Phản hồi mong đợi | Khi lỡ đà |
| --- | --- | --- |
| Từ khoảng trống giữa phòng, phóng lên dưới bệ trái | Thân bám ngược ở A, chốt sáng | Đứng trên bệ không kích A, thả xuống và đổi góc |
| Băng qua vách giữa, dùng gờ thấp bên phải để bật vào B | Cả hai chốt sáng, cửa trần mở | Nếu chạm cạnh bệ, nhảy lùi vào khoảng dưới B |
| Rời mặt dưới, vòng qua mép bệ để tiến tới trần trái | E đón thân từ phía dưới | Quay về bệ nghỉ bên trái nếu trượt trần |

**Đường khác cần thử.** Lấy B trước bằng bệ bên phải, trở về A rồi dùng mép trái để ra E.

**Tình huống dễ kẹt.** Thử bắn thẳng vào mặt trên đúng vị trí chiếu của mỗi chốt. Yêu cầu chốt chưa sáng. Kiểm cả khả năng bật khỏi mặt dưới sau khi dừng lâu.

Thoát qua E sau khi chốt đủ và toàn bộ cơ thể qua lỗ. Không có cắt, chia hay cổng chuyển.

## 5. Cơ quan và trạng thái

| Cơ quan | Tác động | Thay đổi cần quan sát |
| --- | --- | --- |
| Hai chốt âm ở bụng kính | Tiếp xúc đỡ có pháp tuyến hướng xuống, tách biệt mặt trên | Chạm phiến kính sai mặt không được mở khóa |
| A và B → E | Bám đúng mặt chốt | Chạm lặp giữ nguyên. Đủ chốt thì cửa cuối giữ mở. |

Lượt mới đặt lại trạng thái. Tải lại lượt đang chơi dùng [quy ước lưu của chương](../README.md). Lực và va chạm dùng chung giữa các phòng, độc lập với tuyến thử.

## 6. Phản hồi hình ảnh và âm thanh

Nhìn từ dưới lên phải phân biệt chốt với mặt trên. Khi treo ngược, thân phải võng theo trọng lực và đường ngắm không bị bệ che. Thử âm tiếp xúc và âm xác nhận chốt tách biệt, kể cả khi cơ thể có nhiều điểm tì cùng lúc.

## 7. Độ khó và chi phí dự kiến

- **Lựa chọn và độ chính xác.** Ước lượng không gian để vòng ra và bắn lên, thay vì căn nhịp. Hụt thì còn bệ thấp gần chốt cao.
- **Đoạn nên đo.** Giữ tư thế treo mặt dưới rồi bật liên tiếp qua hai cạnh, kiểm lớp vẽ thân trước kính. Theo dõi thời gian vật lý, vẽ lớp kính và cấp phát bộ nhớ. Chưa gán ngân sách riêng cho phòng.

## 8. Chơi thử và hồi quy

Chạy hai phương án ở mục 4 bằng thao tác thật, rồi thử lại sau khi chạm sai mặt, tạm dừng giữa cú phóng và tải lại khi vừa bật chốt. Theo dõi tuyến C12 → C13 → C14. [Ma trận thử chung](../README.md).

## 9. Hiệu năng trên thiết bị

Cần số liệu trên thiết bị thật cho tình huống ở mục 7. Kết quả điều khiển trong bản chạy tự động không cho biết FPS của điện thoại.

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/12`. Kiểm tra hồ sơ cũ không biến số bệ thành các chốt đã mở, chơi lại không cấp trùng thưởng. Ghi phiên bản build, lượt qua và lỗi còn mở tại [biên bản kiểm chứng](../../../../Verification/PetFreeGlass/README.md). Hồ sơ này mô tả ý đồ thiết kế.
