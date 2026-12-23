# COghe Pet Life · C20 · Storm Drain

## 1. Định danh, phạm vi và trạng thái

**Bản thiết kế thử 1 · 23/12/2026 · Codex** · `coghe.pet.c20` · Campaign 20 · `Assets/Playable/COgheSlimeS120.unity` · `Room20.asset`.

Theo yêu cầu tự do chọn đường từ C11. Thay tuyến nâng phao tới trần bằng đường nước dưới cửa, đường gió trở về và ba chốt ở sàn, bụng bệ, vách. [Bố trí cũ · High Tide](../../PetFlood/C20/README.md) giữ để đối chiếu. [Quy tắc, nguồn và tiêu chí chung](../README.md) · [Bản vẽ gốc của phòng](../../../../../Studies/PetLife/Assets/Editor/FreePlan.cs).

| Mốc | Tình trạng |
| --- | --- |
| Ý tưởng và bản vẽ | Đã mô tả tuyến thử bên dưới |
| Chơi được, đọc được, nghiệm thu | Đối chiếu [biên bản thử](../../../../Verification/PetFreeGlass/README.md). Chưa kết luận cảm giác chơi hoặc hiệu năng điện thoại. |

## 2. Mục tiêu và nhịp chơi

Kết chương bằng chuỗi thay đổi môi trường. Một cú lao từ bệ xuất phát có thể làm nứt tấm kính, bật ngược và đậu lên chốt đáy. C21 mở sang thử thách biến hình của chương kế.

Không hiện thứ tự chốt. Cần thử với chỉ số tối thiểu đủ vào phòng, bỏ qua mọi trợ lực. Thắng và quyền chơi C21 theo tiến trình Pet Life.

## 3. Sơ đồ chính diện v1 và điều khiển

S trên bệ trái. A dưới mép bệ, tường giòn trước kênh nước, B ở bụng bệ giữa, cửa trượt ở phải. C cạnh luồng khí sát kính phải. E cao bên trái.

```text
───────────────────────────────────────────────────
│                                                 │
│                                                 │
E                                                 │
│                   ←    ←    ←      ━━━━R━━━━━   │
│                                                 C
│      ━━━!━━━                                    │
│                               ░            ↑    │
│             *                 ░             *   │
│             █   ══════K════   ░        ◆   ↑    │
│             █        B        ░        ◆        │
│   S         █                 ░       ◆◆        │
│━O━━━P━━     █                 ╫       ◆    ↑    │
│~~~~~~~~~~~~~×~~~~~~~~~~~~~~~~~╫~~~~~~~◆~~~~~~~~~│
│             ×                 ╫      ◆          │
│             ×   →    →   *    ╫   f             │
───────A───────────────────────────────────────────
```

`S` là điểm vào. `E` là lỗ cuối. A, B và C là chốt độc lập. `━` kính, `█` vách kính, `═` bệ bám được cả mặt dưới, `░` phủ trơn, `◆` mặt nảy, `×` kính giòn, `╫` cửa trượt, `~` mặt nước, `*` sao, `P` tăng lực, `K` khiên, `O` bình oxy, `R` điểm hồi, `!` laser, `f` cá. Mũi tên chỉ hướng lực môi trường.

Phác thảo tương đối, không đo khoảng hở bằng số ký tự. Kính không phủ trên vách và trần đều bám được. Kéo ngược hướng muốn bật rồi thả. Camera theo thân, giữ khung lúc ngắm. Hộp khóa xoay.

## 4. Tuyến thử và phục hồi

| Cú đánh hoặc nhóm thao tác | Phản hồi mong đợi | Khi lỡ đà |
| --- | --- | --- |
| Lao chếch xuống chân vách giòn. Từ A phóng thấp lần nữa | Nứt rồi thủng, mở đường sang đáy kênh | Nếu trượt A, quay lại chạm sàn dưới bệ trước khi lặn tiếp |
| Phóng lên B, đợi nhịp rồi bật chếch xuống dưới cửa. Lách dưới vách nảy và lên theo gió tới C | Cả ba chốt sáng. Hơi hồi khi lên khỏi nước | Sai nhịp thì trồi lên gần B, tránh nán ở vùng cá. Đừng ép sát mép cửa đang khép |
| Đổi hướng từ kính phải về bệ giữa rồi dùng gió ngang về E | Đến phía trên dải laser, bật ngay qua lỗ trái | Nếu trượt nhịp gió trên, lấy đà lại từ bệ giữa hoặc mặt kính |

**Đường khác cần thử.** Thử bỏ tường nguyên, lấy cao từ bên trái rồi vòng xuống B trước. So với tuyến qua tường, đo độ dễ lấy lại đường khi quên A.

**Tình huống dễ kẹt.** Tạm dừng lúc cửa mở, thử quay đầu trong nước trước khi hết hơi, quan sát cả trường hợp mất nhịp cạnh cá và khi tiếp đất ở laser cuối.

Thoát qua E sau khi chốt đủ và toàn bộ cơ thể qua lỗ. Không có cắt, chia hay cổng chuyển. Hết hơi thì chờ màn báo ngạt và chọn Retry.

## 5. Cơ quan và trạng thái

| Cơ quan | Tác động | Thay đổi cần quan sát |
| --- | --- | --- |
| Tường giòn, cửa, dòng, mặt nảy và hai luồng gió | Cửa theo nhịp độc lập, nước cản và đẩy ngang. Gió phải nâng, luồng cao đẩy trái theo chu kỳ | Kính vỡ giữ trạng thái. Rời nước không giữ lực nổi. Chốt C chỉ mở E khi đủ A và B |
| A, B và C → E | Bám đúng mặt chốt | Chạm lặp giữ nguyên. Đủ chốt thì cửa cuối giữ mở. |

Lượt mới đặt lại trạng thái. Tải lại lượt đang chơi dùng [quy ước lưu của chương](../README.md). Lực và va chạm dùng chung giữa các phòng, độc lập với tuyến thử.

## 6. Phản hồi hình ảnh và âm thanh

Cần đọc được đồng thời đường bơi dưới cửa, vùng cá và mặt nảy. Sau khi đổi hướng ở C, tín hiệu E phải khác rõ cảnh báo laser gần đường về. Thử âm tiếp xúc và âm xác nhận chốt tách biệt, kể cả khi cơ thể có nhiều điểm tì cùng lúc.

## 7. Độ khó và chi phí dự kiến

- **Lựa chọn và độ chính xác.** Lập kế hoạch vào nước, căn chu kỳ cửa và biết bỏ qua trợ lực. Đo riêng lần đầu và lúc đã học được đường tắt.
- **Đoạn nên đo.** Nước, cá, cánh cửa, gió theo nhịp và hiệu ứng vỡ kính ở lượt đi, cảnh báo laser khi camera đổi hướng ở lượt về. Theo dõi thời gian vật lý, vẽ lớp kính và cấp phát bộ nhớ. Chưa gán ngân sách riêng cho phòng.

## 8. Chơi thử và hồi quy

Chạy hai phương án ở mục 4 bằng thao tác thật, rồi thử lại sau khi chạm sai mặt, tạm dừng giữa cú phóng và tải lại khi vừa bật chốt. Theo dõi tuyến C19 → C20 → C21. [Ma trận thử chung](../README.md).

## 9. Hiệu năng trên thiết bị

Cần số liệu trên thiết bị thật cho tình huống ở mục 7. Kết quả điều khiển trong bản chạy tự động không cho biết FPS của điện thoại.

## 10. Tích hợp và nghiệm thu

Giữ vị trí lưu `1/19`. Kiểm tra hồ sơ cũ không biến số bệ thành các chốt đã mở, chơi lại không cấp trùng thưởng. Ghi phiên bản build, lượt qua và lỗi còn mở tại [biên bản kiểm chứng](../../../../Verification/PetFreeGlass/README.md). Hồ sơ này mô tả ý đồ thiết kế.
