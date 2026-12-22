# COghe · Bubble Dive

## 1. Định danh, phạm vi và trạng thái

- `PetBubbleDive` · Sức bền · Bốn bài tập và thử nghiệm thứ tư trong Play Lab · 21/12/2026 · v3.
- [Luật chung](../../../COGHE_LEVEL_DESIGN_RULES.md) · [Hình ảnh](../../../ArtDirection/COghe/STYLE_RULES.md) · [Bộ điều khiển](../../../../Studies/PetLife/Assets/Arcade/BubbleDive.cs) · [Bể](../../../../Studies/PetLife/Assets/Arcade/DiveTank.cs).
- Mẫu thử trong Pet Life. Đã chạy điều khiển mô phỏng. Phản ứng người chơi và hiệu năng trên thiết bị còn phải đo.

[Ảnh E1–E4 bản v2](../../../Verification/COghePetLife/MiniGames/review.html) · [Kiểm tra tích hợp v2](../../../Verification/COghePetLife/MiniGames/README.md) · [Kiểm tra quán tính và vòng khí v3](../../../../Studies/PetLife/Assets/Arcade/ImpactWaterProof.cs)

## 2. Mục tiêu trải nghiệm

Bơi một mạch lên mặt bể, bắt bóng khí. Ngón tay dẫn hướng cả thân COghe. Giữ để thu hẹp thân qua khe, thả để phồng ra và bắt được bóng xa hơn ở đoạn rộng. Mỗi bóng thứ tư và bóng cuối của bài luyện là cơ hội lấy thêm điểm.

| Mốc mở sớm nhất | Số bóng | Tốc độ đích lần đầu, điểm/giây | Kỹ năng |
|---|---:|---:|---|
| E1 | 4 | 100–116 | Đổi hướng qua hai phía bể, không có vật cản |
| E2 | 7 | 106–138 | Thu thân qua vòi tĩnh, khe cuối buộc giữ để lấy bóng vàng |
| E3 | 11 | 115–156 | Đón dòng chảy ngang từ bóng thứ ba. Thu thân qua khe vàng ở bóng 8 và 11 |
| E4 | 16 | 126–175 | Thả để phồng qua bốn vòng tím xen kẽ giữ để co qua bốn khe vàng |
| Play Lab | 16 | 106–175 | Giữ bố cục ban đầu, ba bóng mở rồi đến vòi và dòng chảy |

## 3. Phác thảo và thao tác

Bể nhìn thẳng, không xoay. Hệ toạ độ dọc 390 × 844 trong vùng an toàn. Buồng bơi từ y=135 tới 724.

```text
               . o .             vệt sáng phía trên
  ╞════!         ◎        !════╡ hai đầu vòi và bóng khí
             ↔   ↓               dòng chảy đẩy ngang
           COghe                 tâm bắt y=478
              ° o                bọt theo lối bơi
  ( AIR  ▬▬▬▬▬▬▬▬▬      ×3 )
  ( ←━━━━━━●━━━━━━━━━━━━→ )     dẫn hướng ngang
```

Chạm ngay bóng đầu có vòng sáng hoặc kéo ngang từ 9 điểm ở bất cứ đâu trong bể để bắt đầu bài luyện. Con trượt dưới cùng dành cho ngón cái để tay không che thân bé. Có thể thả ngoài bể. Khi thả, hướng đích gần nhất được giữ lại, bé dần nở ra. Tâm di chuyển từ x=50 đến 340. Bài này không có mặt bám, lỗ, phân tách hay camera xoay.

## 4. Lời giải, kết thúc và phục hồi

| Lệnh | Chuyển trạng thái | Tín hiệu | Sửa sai |
|---|---|---|---|
| Chạm bóng hoặc kéo ngang | Bể tĩnh → bơi | Vệt bọt khí đuổi theo, tiếng nước | Kéo lại gần bóng trước khi nó ngang miệng |
| Bám đường tâm bóng | Bắt khí → nạp hơi | Vòng sáng vỡ, thanh AIR tăng, điểm chuỗi tăng | Bóng hụt nảy trở lên trong 0,48 giây để thử lại tại chính chỗ vướng |
| Giữ ngón tay, đón khe | Co thân, lọt giữa hai đầu vòi | Hai đệm cam có dấu !, mũi tên hướng vào khe | Va cạnh mất hơi. Hụt hai lần giảm tốc độ |
| Căn vào giữa rồi nhấc ngón tay ở trạm 3, 7, 11 và 14 của E4 | Phồng thân lấp vòng trong, được 150 điểm cơ bản | Hai mũi tên hướng ra ngoài, hình COghe bên trong nở ra và vòng chuyển sang màu bạc hà | Nếu vẫn giữ ngón, vòng bật về để thử lại. Có thể chạm lại ngay sau khi qua vòng |
| Bắt đủ bóng của bài | Dừng bể, kết quả | Điểm và số bóng | Chơi lại với đường đổi bên |

Hết hơi ở một trạm sẽ dừng và nạp miễn phí trong 0,78 giây, giữ nguyên số bóng và điểm. Chạm mới để tiếp tục. Mất focus hoặc hủy chạm dừng bể đến cú chạm mới. Khởi động lại trả toàn bộ bể về đầu đường.

## 5. Cơ quan và kiến trúc

- `BubbleDive` quản lý bước mô phỏng, hướng, tốc độ, AIR và va chạm lúc tâm bóng cắt ngang miệng. `DiveTank` đọc cùng toạ độ để vẽ. Hàm Demo chỉ phát lệnh chạm.
- V2 đổi vận tốc ngang tức thời khi đổi hướng. V3 giữ vận tốc qua các bước mô phỏng. Lực bơi và dòng chảy đưa thân dần về tốc độ đích dưới sức cản. Chạm tường dội 22% vận tốc ngang, va mép vòi bị hất về tâm khe. Thả ngón làm tốc độ nổi đích giảm 14%. Sau lần hụt, bé hãm lại rồi mới bơi lên. Đây là mô hình lực đơn giản trong không gian 2D của phòng tập.
- Vòng phồng E4 rộng 144 điểm. Trước lúc miệng chạm vòng, thả ngón khoảng 0,12 giây để thân kịp giảm độ co từ 1 xuống dưới 0,36. Vòng có thể đón bé đã thả sớm hơn nếu vẫn giữ đúng hướng. Khe vàng kế tiếp cần bấm giữ lại.
- Mỗi trạm cách nhau 231 điểm. Trong bài luyện, nửa khe thường từ 75 tới 45. Các khe hẹp có nửa rộng 30, buộc giữ để co thân vì nửa rộng chịu va chạm giảm từ 31 xuống 16. Bán kính bắt bóng cũng giảm từ 42 xuống 34. Dòng chảy đưa cả vòi và bóng sang hai bên, đồng thời đẩy nhẹ vào thân. Có thể hụt và tập lại bao nhiêu lần tùy thích. Không thể giữ yên một chỗ để chờ trạm khó trôi qua.
- Tải da và hình thái bên ngoài không chi phối luật bắt bóng. Bé luôn là một cá thể. Không phát sinh vật cản hay collider 3D phụ.

## 6. Hình ảnh và phản hồi

Nền phòng lab Pet Life sau lớp kính xanh mờ. Các đầu vòi thuôn có dấu cảnh báo, bóng thường có biểu tượng bọt, bóng vàng có sao. Mắt hướng tới bóng, thân nghiêng theo vận tốc bơi. Khi bắt được bóng, thân nảy và hạt sáng tan. Chế độ giảm chuyển động tắt nghiêng, tia thưởng và vệt bơi. Âm thanh theo các sự kiện splash, swim, star, combo và miss. Chạm hờ trước khi bơi không làm mất hơi.

## 7. Độ khó và ngân sách

Tốc độ tăng theo số bóng trong từng bài, giảm 32% sau hai lần hụt cho đến lần bắt được. Trong mỗi chu kỳ 32 bố cục chơi lại, ba lần thắng đầu tăng tốc độ đích thêm 2 điểm/giây mỗi lần, tăng nhịp quét và lực nước ở trạm có dòng chảy. Dải mũi tên ngang chỉ chiều nước tác dụng vào COghe. Điểm cơ bản cho bóng thường là 100, vòng phồng 150, bóng vàng 200. Thưởng thêm 10 cho mỗi bóng trước trong chuỗi, tối đa 80. AIR mất 8,2% mỗi giây bơi lên theo nhịp bình thường, va đệm mất 22%, hụt bóng ở đoạn trống mất 7,5%, bắt được hồi 27%.

Mỗi bước nhỏ tối đa 10 ms. Vẽ tối đa ba trạm, 28 hạt nền và 10 mẫu đuôi. Tái dùng PetUI và một mảng lịch sử. Mục tiêu 60 hình/giây trên iPhone cần số đo thiết bị.

## 8. Chơi thử và hồi quy

**V3 · 21/12/2026.** Mono và UnityEngine.CoreModule, cử chỉ mô phỏng, bỏ lớp vẽ. Mỗi chế độ chạy 32 bố cục ở 13, 15, 30, 60, 90 và 120 Hz. Lượt giải dùng ngón tay dẫn theo tâm bóng. Lượt phục hồi lái sát trái 16 giây, xen hủy thao tác mỗi hai giây rồi chơi tiếp. Đủ 1.920 lượt thắng, mỗi lượt xác nhận bắt đầu luyện tập một lần.

| Bài | Thời gian mô phỏng lượt giải | Thao tác |
| --- | ---: | --- |
| E1 | 8,10–8,62 giây | Đổi hướng ngang |
| E2 | 12,72–13,40 giây | Thu thân |
| E3 | 18,13–19,00 giây | Thu thân và bù dòng chảy |
| E4 | 24,03–25,03 giây | Bốn lần nhấc ngón để phồng, xen thu thân và bù dòng chảy |

Kiểm tra riêng ở 30, 60 và 120 Hz xác nhận khi đảo ngón, thân còn trôi theo chiều cũ rồi mới quay đầu. Hủy thao tác dừng chuyển động. Cố giữ ngón liên tục ở E4 không vượt được vòng thứ ba. Thả và bơi tiếp vẫn hoàn thành trong cùng lượt.

### Kết quả cũ

V2 dùng Mono và UnityEngine.CoreModule với PetTouch thật và lớp vẽ giả lập. Mỗi chế độ thử 32 hạt giống ở 13 / 15 / 30 / 60 / 90 / 120 Hz. Lượt giải dùng cử chỉ `Demo`. Lượt phục hồi thêm 16 giây lái sát trái, sau đó hủy cử chỉ mỗi hai giây trong 22 giây đầu rồi tiếp tục.

| Chế độ | Giải / phục hồi | Giây mô phỏng khi giải |
|---|---|---|
| Bậc 1 | 192/192 và 192/192 | 8,38–8,47 |
| Bậc 2 | 192/192 và 192/192 | 13,18–13,31 |
| Bậc 3 | 192/192 và 192/192 | 18,76–18,87 |
| Bậc 4 | 192/192 và 192/192 | 24,66–24,77 |
| Play Lab | 192/192 và 192/192 | 26,75–26,87 |

Chạm con trượt rồi nhả tại chỗ chưa mở lượt trong bài luyện. Khi hàm thu năng lượng từ chối, bể vẫn đứng yên. Khi chấp nhận, mỗi lượt thắng gọi hàm này đúng một lần, kể cả khi hụt và phục hồi.

Kết quả riêng của Play Lab v1.

| Ca | Bằng chứng |
|---|---|
| Lái thẳng theo tâm, phát cử chỉ bằng Demo | 16 biến thể × 6 tần số. Cả 96 lượt đủ 16 bóng, không va. Thời gian mô phỏng 26,74–26,80 giây |
| Cố tình lái sát trái 16 giây, sau đó bơi tiếp | 96/96 hoàn tất |
| Gọi Cancel trong giây thứ 8 rồi đưa ngón tay lại | 96/96 hoàn tất |
| Độ dễ hiểu khi chưa chơi và cảm giác giữ bằng ngón cái | Chưa kiểm chứng với người mới |

Các kiểm tra trên dùng Mono C#, UnityEngine.CoreModule của dự án, PetTouch thật và PetUI thay thế trong bài kiểm tra, chọn xen kẽ chế độ giảm chuyển động. Tần số đầu vào 13/15/30/60/90/120 Hz. Không dùng điểm đặt trực tiếp để ép thắng.

## 9. Kiểm chứng thiết bị

Cần đối chiếu ảnh thật ở đầu đường, qua trạm thứ tám, AIR cạn và nhận điểm cuối. FPS thực, nhiệt, frame time và âm lượng qua loa điện thoại chưa được đo riêng cho trò này. Các tần số mô phỏng không dùng để suy ra FPS thực.

## 10. Tích hợp

Mỗi bậc luyện cần mốc tiến hóa tương ứng và đã hoàn thành bậc trước của trò này. Model lưu điểm cao và thành tích riêng từng bậc. Lượt bắt đầu khi chạm bóng hoặc chủ động kéo ngang. Play Lab giữ luật chạm bể để bơi ngay, bỏ qua bóng hụt, chọn Restart để thử lại cùng đường và Play again để đổi biến thể. Chơi thử không trừ năng lượng, không thay đổi hồ sơ, không cộng XP hay phát tinh thạch.
