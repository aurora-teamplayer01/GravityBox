# COghe · Smash Lab · Sức mạnh

17/12/2026 · [Hồ sơ mẫu](../LEVEL_TEMPLATE.md) · [Quy tắc](../../../COGHE_LEVEL_DESIGN_RULES.md) · [Hình ảnh](../../../ArtDirection/COghe/STYLE_RULES.md) · [Mã trò chơi](../../../../Studies/PetLife/Assets/Arcade/SmashLab.cs)

## 1. Định danh, phạm vi và trạng thái

`PetSmashLab` · Pet Life · v3 · 21/12/2026. Trò Sức mạnh có bốn bài trong phần luyện tập từ E1 và một lượt chơi tự do trong Play Lab. Đã thử luật vật lý, độ khó và khôi phục bằng điều khiển mô phỏng, chờ thử cảm giác trên điện thoại.

[Ảnh E1–E4 bản v2](../../../Verification/COghePetLife/MiniGames/review.html) · [Kiểm tra tích hợp v2](../../../Verification/COghePetLife/MiniGames/README.md) · [Kiểm tra lò xo v3](../../../../Studies/PetLife/Assets/Arcade/ImpactWaterProof.cs)

## 2. Mục tiêu trải nghiệm và vị trí trong tiến trình

Dùng ngón tay nén COghe thành một khối lùn dẹt rồi thả. Người chơi cảm nhận sức mạnh qua số lớp kính vỡ, âm sắc và cơ thể bật trở lên. Mọi đợt đều giải được bằng các cú nhẹ, không cần mua nâng cấp. Mục tiêu nâng cao là tính thời điểm để đạt chuỗi phá dài.

| Mở từ | Mục tiêu | Bố trí theo đợt | Khoảnh khắc cần nhận ra |
|---|---|---|---|
| E1 | 3 cột | 3 cột băng, mỗi cột 3 ô | Kéo đủ ba vạch để xuyên sạch một cột trong một cú |
| E2 | 5 cột | 2 cột cạnh nhau rồi 3 cột, cột giữa có ô cam ở đỉnh | Phá ô cam trước sẽ làm hai cột cạnh bên vừa đủ thấp để dọn sạch trong lượt tiếp |
| E3 | 6 cột | Tìm lò xo ở cột giữa, sau đó đổi cột và thêm tia di động | Chỉ kéo một vạch ở ô lò xo. Kết hợp với tia di động để xuyên thêm tầng |
| E4 | 9 cột | Lò xo, tia di động, giáp giữa cột, cuối cùng hai tầng giáp chắn ngay trên các ô đặc biệt | Xen cú nhẹ và cú mạnh, chọn thứ tự chọc thủng giáp để sóng nổ lan sang bên |

Mỗi bài sau cần thắng bài trước cùng hệ. Trong Play Lab vẫn chơi chuỗi gốc gồm băng, phản ứng dây chuyền có tia, rồi giáp.

## 3. Phác thảo, hình học, camera và thao tác

Khung dọc 390 × 844 theo safe area, camera chính diện cố định. Bên dưới là phác thảo v1, nhìn từ trước.

```
                  89       195      301   x
245     neo ───────┴───── COghe ─────┴───── neo
                            ▰▰▰           lực
340             ━━━━━━━ ✦ ━━━━━━━━━━━     tia thưởng ở đợt 2–3
356                ▒        ▒        ▒    tầng trên cùng đợt 3
                   ▒        ▒        ▒
                   ▒        ▒        ▒
                   ▒        ▒        ▒
                   ▒        ▒        ▒
                   ▒        ▒        ▒
668             ━━━━━    ━━━━━    ━━━━━   đáy
```

Chạm ở bất cứ đâu trong y 135–724. Kéo ngang để chọn cột theo vị trí ngón tay. Vùng cột giữa rộng 104, hai vùng biên mở đến mép. Kéo xuống 19, 54 hoặc 90 đơn vị để tích 1, 2 hoặc 3 vạch. Kéo ra ngoài sau khi đã bắt đầu vẫn có hiệu lực. COghe có vị trí xuất phát trên màng đàn hồi. Mỗi ô cao 52, rộng 94, đủ cho thân khi lao dọc. Không có cửa thoát, góc xoay, lệnh bám kính hay chia tách cơ thể trong trò này.

## 4. Lời giải, kết thúc và phục hồi

| Thao tác | Kết quả và phản hồi | Sửa sai |
|---|---|---|
| Nén đủ ba vạch rồi thả lần lượt ở ba cột | Mỗi cú phá cả ba tầng của đợt đầu. Mỗi cột sạch sáng đèn bạc hà. | Nén nhẹ hơn vẫn phá được từng tầng. Thả trước vạch đầu giữ nguyên bàn. |
| Đập ô cam khi cột lân cận còn đầy | Sóng ngang phá thêm ô trên của mỗi cột kề. Ô chớp vàng cộng hai đơn vị lực khi bị đập trực tiếp. | Chọn sai thứ tự vẫn giải được, không có giới hạn số lần đập. |
| Kéo từ 19 đến dưới 54 điểm, thả trên ô lò xo tím có một vạch | Lò xo bật mạnh, cộng ba đơn vị lực sau khi vỡ. Thưởng từ tia di động tính riêng. | Kéo quá mạnh làm cong lò xo và bật ngược. Ô nứt còn lại chỉ cần thêm một lực. Sóng từ cột cạnh cũng phá được ô nhưng không nhận lực thưởng. |
| Canh tia thưởng vào vùng sáng rồi thả | Thêm hai lực. Giáp dùng hai lực. Cú yếu làm nứt giáp để phá tiếp. | Bỏ qua tia thưởng và gõ tiếp tới khi cả ba cột trống. |

Đợt mới chỉ nạp khi mọi cột đang chơi đều trống và COghe đã bật lên. Thắng sau cột cuối của bài và lần nảy cuối. Chọn cột đã sạch trả lời nhắc. Trong lúc lao, nảy lên hay nạp đợt, ngón tay mới không ghi đè cú cũ. Mất focus khi đang nén sẽ nhả lực an toàn. Retry đặt lại bàn cùng bố cục.

## 5. Cơ quan, trạng thái và kiến trúc dùng lại

Ở v2, mỗi lần phá một tầng, vận tốc lại trở về 730 điểm/giây và mọi cú nảy đều dài 0,53 giây. V3 dùng độ nén để tính vận tốc rời màng. Sau va chạm, băng giữ 74% và giáp giữ 48% vận tốc ngay trước khi vỡ. Ô chớp và lò xo thêm xung lực. Mức ép thân và khoảng bay của mảnh vỡ phụ thuộc va chạm. Khi bật trở lại, đế bù lực đủ tới màng, phần vận tốc dư quyết định độ vọt qua màng. Đây là mô hình một chiều trong khung tập.

`PetArcade` cung cấp thao tác, tín hiệu âm thanh và tư thế pet. `SmashLab` giữ bảng ba cột, tối đa sáu tầng mỗi cột. `Ready → Drop → Hit → Drop → Bounce → Ready/Rise`. Lực tiêu hao tại từng mặt trên, trạng thái va chạm chặn nhảy qua lớp, bước con tối đa 8 ms. Một ô bị sóng đánh không phát thêm sóng. Đáy và cột kề dùng cùng số tầng còn lại với hình vẽ. Thân 3D dùng biến dạng khi nén, lao và bật. Tiếp xúc được tính theo trục cột và vị trí chân, không mô phỏng va chạm độc lập của từng hạt với từng mảnh kính.

## 6. Hình ảnh, animation và phản hồi

Giữ ánh sáng và COghe của phòng tập Pet Life, kính xanh vát mép trên đế bạc. Ô cam có tia ngang, ô tăng lực có chớp, ô giáp có khiên. Ba vạch trên màng biểu diễn lực. Các âm grab, stretch, release, crack, combo, star, hit và miss đi theo thao tác hoặc tiếp xúc thật. Mảnh vỡ tắt khi bật giảm chuyển động. Mỗi ô mang 10 điểm cộng 5 cho mỗi ô trước đó trong cùng cú và thêm 5 nếu chạm tia thưởng.

## 7. Độ khó và ngân sách runtime

Play Lab gồm 9, 13 và 18 ô qua ba đợt. Bài E1–E4 lần đầu có lần lượt 9, 18, 26 và 49 ô. Trong 32 bố cục chơi lại, E1 thêm từ một đến hai tầng ở một cột, E2 thêm một tầng bên ở đợt cuối. E3–E4 tăng dần tốc độ tia và giảm nửa vùng bắt từ 36 tới 30 điểm trong ba lần thắng đầu mỗi chu kỳ. Thử lại sau khi hủy giữ nguyên bố cục. Vòng đệm 12 hiệu ứng vỡ, mỗi hiệu ứng tối đa 10 mảnh, tự hết sau 0,53 giây. Vẽ qua mesh UI chung. Không tạo rigidbody, nguồn sáng hay vật thể Unity cho từng mảnh.

## 8. Chơi thử và hồi quy

**V3 · 21/12/2026.** Kiểm tra riêng C# bằng Mono và UnityEngine.CoreModule, mô phỏng chạm, bỏ lớp vẽ. Mỗi chế độ chạy 32 bố cục ở 13, 15, 30, 60, 90 và 120 Hz. Cách thứ nhất nhắm lò xo bằng một vạch, các ô khác kéo tối đa. Cách thứ hai hủy thao tác rồi chỉ đánh nhẹ. Cả 1.920 lượt đều thắng, mỗi lượt chỉ ghi nhận bắt đầu một lần.

| Bài | Số cú theo cách thứ nhất | Thời gian mô phỏng theo cách thứ nhất |
| --- | ---: | ---: |
| E1 | 3–4 | 5,03–6,77 giây |
| E2 | 5–6 | 8,83–10,77 giây |
| E3 | 7–9 | 11,91–15,40 giây |
| E4 | 13–17 | 21,99–28,40 giây |

Ở 30, 60 và 120 Hz, bài E3 bố cục đầu tiên phân biệt được hai thao tác. Thả ở 36 điểm dọn sạch cột giữa. Thả ở 100 điểm làm cong lò xo và bật ra, có thể đánh tiếp tới khi thắng trong cùng lượt. Các khoảng đo trên dành cho kịch bản thử. Người chơi có thể chọn chiến thuật và thời điểm khác.

### Kết quả cũ

Kiểm tra C# riêng ngày 17/12/2026 dùng UnityEngine.CoreModule của dự án, cấu trúc PetTouch và bộ điều khiển thật, thay lớp vẽ bằng lớp rỗng. 30 seed từ −15 tới 14, ở 15/30/60/120 Hz, mỗi seed chạy hai cách. Cách một dùng `Demo` kéo đầy. Cách hai thả ở 26 đơn vị để kiểm tra cú yếu và giáp nứt. Đầu mỗi lượt kéo từ y 640 tới 841, hủy, thả, rồi thử vuốt ngang không tích lực. Cả 240 lượt qua chín cột. Chuỗi tự động kéo đầy mất 19,5–24,6 giây mô phỏng. Mỗi bước kiểm tra giới hạn vị trí và độ co giãn. Cảm giác chạm và thời lượng của người mới cần chơi thử.

Kiểm tra v2 cùng ngày bằng bộ chạy C# tạm với lớp vẽ rỗng. 48 seed từ −8 đến 39, 13/15/30/60/90/120 Hz, bốn bài và chế độ gốc, mỗi cấu hình hai đường thử. Đường thứ hai gồm hủy, kéo thiếu lực, thử từ chối bắt đầu rồi phá bằng cú nhẹ. Cả 2.880 lượt đều thắng và chỉ xác nhận chi phí thành công một lần. Kéo đầy qua E1–E4 cần lần lượt 3, 5, 7–10 và 13–18 cú. Thử thêm 512 lượt với cử chỉ ngẫu nhiên, kéo ngoài khung và hủy trước khi quay lại lời giải tại 15/30/60/120 Hz, cả 512 đều phục hồi.

## 9. Bằng chứng hiệu năng trên thiết bị

Đây là thử nghiệm luật ở các bước thời gian khác nhau. FPS, p95, nhiệt độ, âm thanh trên máy thật và hình ảnh thuộc kiểm tra tích hợp chung. Chưa có kết quả đo riêng cho trò này.

## 10. Tích hợp, tương thích và nghiệm thu

Lưu bài tập theo hệ Sức mạnh (0), cấp bài 0–3. Lần đầu nhả đủ lực vào cột còn ô mới gọi `StartMove`. Phần luyện tập quản lý chi phí, điểm kỹ năng và kỷ lục từng bài. Chế độ tự do (`tier = -1`) vẫn tách khỏi tiến trình. Chờ đánh giá trực tiếp của người chơi cho bốn bài mới.
