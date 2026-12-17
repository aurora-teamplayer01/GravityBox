# COghe · Nuôi một sinh vật biết nhớ

[Bản chơi Unity và hướng dẫn thử](../Docs/Verification/COghePetLife/README.md) · [Ảnh trong game](../Docs/Verification/COghePetLife/review.html)

**Game Design Document 1.4 · 17/12/2026 · Nhánh `codex/coghe-pet-life` · Nền phát hành `5bdd3701`**

> Hai đứa mình đều cho COghe tập đẩy lõi. Con của bạn vừa phá vỏ đã giương đôi càng lên cao. Con của mình chống hai nắm tay to tướng xuống đất rồi ngẩng lên. Nhớ hồi hai tay nó còn bé xíu, phải tì cả cằm xuống mới đứng vững.

Đích thiết kế là để người chơi kể được một chuyện tương tự về **con của mình**. Bằng chứng tốt nhất là hai người nuôi cùng một giống, đến cùng cấp, cùng thích một môn, nhưng nhận ra đúng bé của mình khi bỏ màu, tên và mũ.

**Phạm vi tài liệu.** Bản thử Unity [Pet Life](../Studies/PetLife/Assets) có vòng chăm sóc, bốn môn tập, chín lần tiến hoá và album cục bộ. Mục 4 ghi luật và chi phí trong bản thử. Thời lượng buổi đầu, nhịp nuôi dài hạn và các tình huống minh hoạ là mục tiêu cần kiểm chứng với người chơi. Tên thương mại còn mở.

| Quyết định | Luật sản phẩm |
|---|---|
| Một thú cưng đồng hành | Nuôi một cá thể từ E0 mới nở qua **9 lần** lột xác E1–E9. E1 trong 5 phút, E2 trong 10 phút từ lúc mở game, E9 sau khoảng 2–3 tháng chơi đều. Sau E9 giữ nguyên bé |
| Bí mật tuyệt đối | Trước khi xác nhận chỉ hiện điều kiện đã đủ hoặc đang thiếu. Không hình bóng, phần cơ thể sắp mọc, bảng dự đoán, tên họ hoặc gợi ý kết quả |
| Vắng chủ | Vắng chăm ≥72 giờ **và** ít nhất hai chỉ số về 0 thì kiệt sức. Hai lần chăm miễn phí cách nhau ≥60 phút để trở lại. Giữ cá thể, đồ, điểm và ký ức |
| Hình dáng | E1 định hình khung thân. Qua từng lần lột xác, bé lớn dần theo khung ấy, mang dấu của bốn môn và cách chăm. E8–E9 phô rõ nhất nét riêng từ nhỏ. Có thể nhuộm lại màu. Chơi offline, hai cá thể vẫn có thể giống nhau |
| Cơ thể mới | Có hành động mới ở nhà, biểu diễn riêng trong bài tập. Lực, khối lượng và va chạm của bài tập giống nhau với mọi hình thái |
| Thoát hộp | Chọn từ **20 màn Slime kéo thả S1–S20**. Không đưa 65 màn Spatial vào game nuôi pet. Nhánh phát hành cũ giữ nguyên |
| Hình ảnh | **COghe Lab**. Thân mực đen trong buồng kính, mắt sáng, nanh và lưỡi. Hình thái trưởng thành có thể nổi bật nhờ khối thân, một đặc điểm riêng hoặc hai đặc điểm phối hợp. Một đến năm mắt đều là kết quả hợp lệ ở E9 |

[Bản chạy phòng thí nghiệm](../Docs/Verification/COghePetLife/review.html) · [Quy tắc biến hình và cách thử](../Docs/Verification/COghePetLife/Lab/README.md). Bối cảnh mới thay thế Đèn vực sâu cho Pet Life. Giữ cùng hệ hạt, nhánh di truyền và chín lần tiến hoá. [Đề xuất cũ](pet-life/ABYSS.md).

Đọc cùng [thiết kế cơ thể và album](pet-life/EVOLUTION.md), [bảng cân bằng và cách thử](pet-life/CHECKS.md), [mô phỏng có thể chạy lại](pet-life/balance.cjs). Các tài liệu này áp dụng riêng cho game nuôi pet. Đề án cũ trên main có năm nhu cầu, chỉ số Trí, xem trước và mười lần tiến hoá đã được thay thế trong phạm vi này.

## 1. Một ngày bên COghe

**Lần mở đầu.** Sau bước chọn nhóm tuổi, người chơi xem [Tín hiệu đầu tiên](../Docs/Verification/COghePetLife/FirstContact/FirstSignal.mp4). Một vật thể lướt qua thung lũng, rơi xuống và mở ra sáu cánh. COghe ngập ngừng rồi chủ động nhảy lên tay nhà khoa học. Cô mỉm cười, đưa bé về phòng lab và nghiêng bàn tay cho bé trượt vào ống nghiệm. Khi lọt qua vành kính, bé thu lại thành giọt mực. Máy quét làm lộ đôi mắt. Bé chào, phát hiện cổng sáng và nhảy qua. Cả đoạn kéo dài khoảng 17 giây. Bấm Skip ở bất cứ cảnh nào để vào phòng 1, hoặc chạm bé khi bé đã vào buồng. Sau ba lần thoát, chính nhu cầu của bé dẫn người chơi tới phần chăm sóc.

**Dựng cảnh.** Phần truyện không lời, chạy bằng Unity với cùng cá thể E0. Từ 0 đến 2,15 giây là cảnh rơi. Đến 5,8 giây khoang mở, bé bật lên. Đến 8,16 giây cô và bé làm quen. Đến khoảng 10,84 giây camera đi theo giọt mực qua vành ống vào buồng kính. Cảnh tiếp dùng lại động tác đáp, chào và bật qua cổng. Chế độ giảm chuyển động đi thẳng tới lời chào. Hồ sơ đã chơi tiếp tục theo tiến độ đã lưu.

**Mỗi lần trở về.** Camera ngang tầm mắt. COghe nhận ra người chơi, nhìn về một đồ vật cụ thể hoặc tự nặn hình thứ mình cần. Chạm vào hình để mang nó tới đúng phòng. Sau khi được chăm, nó tự chọn một cách đáp lại trong 1–2 giây. Người bận có thể dừng ở đây. Người muốn chơi lâu hơn đi tập, lấy tinh thạch, trở về với một cử chỉ vừa học.

**Mỗi lần lớn.** Đủ điều kiện chỉ làm nút tiến hoá sáng lên. Người chơi chọn lúc lột xác, thử lại một trò cũ bằng cơ thể mới rồi mở trang ký ức vừa ghi. Đây là lúc cả ba phần chạm nhau.

### Buổi đầu tiên theo đồng hồ của người chơi

**Ý đồ.** Người chơi biết cách giúp COghe trước khi học cách nuôi bé. Mỗi cảnh chỉ giới thiệu một thao tác. Khi người chơi thử điều khiển ở phòng 4, sự thay đổi trong hành vi có nguyên nhân trực tiếp từ ba phòng trước. Bé thể hiện nhu cầu qua nét mặt, động tác và hình táo. Kết thúc phần chăm là cơ hội chơi tiếp đúng căn phòng vừa bị chặn.

| Đồng hồ mẫu | Hành động | Phản hồi và tính năng mở ra |
|---|---|---|
| 0:31 | Xem phim và cảnh bé tỉnh dậy | Vào thẳng Glass House. Các mục nhà, cửa hàng và tiến hoá chưa xuất hiện |
| 0:45 | S1 · Kéo ngược rồi thả cho bé đáp lên nút vàng ở sàn, bật tiếp qua cửa vừa mở | +1 Drop. Thanh No 45 → 38 |
| 1:47 | S5 · Luồn qua khe, lấy đà lên bậc | +1 Drop. No 38 → 31. Bàn tay gợi ý đổi hướng theo nơi bé bám |
| 2:11 | S6 · Bật qua đệm xanh, chạm nút ở vách và trần, đáp lên bệ rồi vòng xuống dưới | +3 Drops. No 31 → 24. Hoàn thành một lượt tập, nhận 1 tinh thạch và 5 điểm tập |
| 2:33 | S13 · Thử kéo tiếp tại phòng 4 | Máy quay đến gần. Bé lắc đầu, nghĩ tới táo, hiện “COghe is hungry!”. Nếu chưa chạm, sau 4,5 giây bé chủ động báo đói |
| 2:43 | Bấm về bếp, kéo quả táo duy nhất đến miệng | Bữa đầu miễn phí +55, No 79. +10 XP, **Lv2 mở phòng tắm** |
| 3:16 | Ngâm ấm, xoa xà phòng, xả rồi lau | Sạch 42 → 100. Tổng 20 XP. Mở trò chuyền bóng |
| 3:48 | Tung hoặc lăn bóng ba lần | Vui 45 → 85. Tổng 30 XP, **Lv3 mở tập tự do, phòng 4 và E1** |
| **4:15** | Giữ một giây để tiến hoá | Chi 3 Drops và 1 tinh thạch. Bé đổi dáng đứng. Chạm quà trống để chơi ngay |
| 4:42 | Gõ hai nhịp cho bé đáp lại | Vui 100. Nút Try room 4 trở lại nơi đã bị đói |
| 5:58 | Chơi Bank & Slide, giữ nhận điểm phụ | Phòng 4 dùng đúng luật và chi phí luyện tập. Chọn một trong bốn môn từ Choose a drill |
| 7:13 | Tự chọn bài, ví dụ đẩy lõi | Sau hai lần thắng thêm, tổng 15 điểm tập, 12 Drops và 2 tinh thạch. Năng lượng còn 54 |
| 7:53 | Di chuyển theo nắng đủ 12 giây | Năng lượng lên 74. Gợi ý lần tiến hoá tiếp theo |
| **8:20** | Lên E2 | Chi 6 Drops và 2 tinh thạch. Mở bong bóng và bài thứ hai của các môn đã qua bài đầu. Những phòng kính cũ vẫn giữ hạng |

**Lúc chơi kính.** Chỉ hiển thị tiến độ, gợi ý thao tác, tạm dừng và chơi lại. Khi chạm, bàn tay mẫu nhường chỗ cho dự báo đường bay. Hướng gợi ý dựa vào vị trí hiện tại. Tạm dừng cho phép bật giảm chuyển động. Mỗi phòng chỉ tính khi cả 32 hạt đã thoát. Ba phòng cộng lại trừ 21 No, 3 Sạch và 12 Năng lượng. Nhận 1 điểm mỗi môn và thêm 1 điểm Linh hoạt. Chi phí này thay cho lượt tập thường đầu tiên. Bỏ dở hoặc thử lại phòng chưa xong đều miễn phí. Ở cảnh báo đói, không gửi lực hoặc trừ tài nguyên. Chỉ camera ở cảnh này đến gần, giảm chuyển động tắt thu phóng và lắc.

**Lúc chăm.** Mỗi phòng đưa ra ngay hành động kế tiếp. Khi lên Lv3, có thể thử phòng 4 trước E1 hoặc tiến hoá ngay. Ở đường gợi ý, sau khi thắng phòng 4, nút Choose a drill mở đủ bốn môn. Lối chơi bóng góp phần tạo nét bẩm sinh, người chơi tự chọn bài tập. Kỳ E2 luôn cần thêm hai lượt thắng sau E1. Các lần ăn sau dùng táo +35 như cũ. Bỏ qua hoạt cảnh vẫn được quà. Không yêu cầu xem quảng cáo, đánh giá hoặc chia sẻ.

**Tiếp tục khi mở lại.** Hồ sơ v5 ghi riêng phòng hiện tại và từng vùng đã tắm. Trước khi chơi bóng xong, không hao nhu cầu theo đồng hồ hoặc tích kiệt sức khi vắng. Khi ứng dụng đóng giữa một phòng kính, tiếp tục từ đầu phòng đó. Hồ sơ v1–v3 đã qua intro giữ nguyên đường chơi riêng. Hồ sơ đã chọn tuổi nhưng chưa xem intro được tiếp tục từ cảnh gặp bé.

Đây là đồng hồ mục tiêu, cần đo lại với người chơi sau khi thêm nút nhấn trong phòng kính và bước ngâm khi tắm. Các mốc tính cả mở game, chọn tuổi và xem xong mỗi hoạt cảnh. [Mô phỏng và tình huống thử](pet-life/CHECKS.md) · [Hình ảnh và phim từ bản macOS](../Docs/Verification/COghePetLife/FirstContact/review.html)

### Màn hình và điều hướng

- **Quan sát 360°** tại Home, Care, bếp, tắm, ngủ, sân nắng và đồ chơi. Kéo thanh 360°, chạm hai bên để quay từng 45° hoặc giữa để trở về phía trước. Khi có nút trở lại bài tập, thanh thu gọn còn kéo và chạm về trước. Tận dụng nền trống ở những phòng cho phép. Dụng cụ và điều khiển phơi nắng có vùng chạm riêng. Mở rộng bệ phòng để dành chỗ cho thiết bị, vẫn giữ khung chính diện khi luyện tập.

- **Home** là mặc định sau phần hướng dẫn. Trên cùng có chân dung kèm Lv, nút âm thanh/cài đặt và biểu tượng album. Chạm chân dung mở bốn nhu cầu. Ở giữa là COghe thật, cao khoảng nửa vùng nhìn. Bên dưới là ba nơi đến **Care · Train · Evolve**. Đồ chơi ở trong Care và dùng ngay trên sàn nhà.
- **Ở nhà**, bé bò vài nhịp rồi dừng lại khám phá. Có lúc đuổi đốm sáng, hắt hơi, nghiêng đầu nghe, ngáp, nhún nhảy, ra hiệu điều mình cần, tự chải chuốt hoặc cúi chào. Vuốt trúng chỗ bé đang đứng để âu yếm. Bé dừng lại trong lúc chủ chạm. Khi kiệt sức hoặc bật giảm chuyển động, bé ở yên trên bệ. Đi lại tự phát không làm thay đổi tâm trạng, điểm hay tài nguyên.
- **Care** mở ngăn gồm thức ăn, bồn tắm, giường, mặt trời, giỏ đồ chơi. Mỗi lần chỉ gợi ý một việc. Khi nhiều thanh thấp, ưu tiên phục hồi → đói → mệt → buồn → bẩn. Nhấn biểu tượng phòng khác luôn được, trừ lúc ngủ cần xác nhận đánh thức. Đồ mua nằm cùng ngăn sử dụng.
- **Train** có bốn biểu tượng cơ thể. Mỗi môn hiện bài sẵn sàng gần nhất, bài đã mở và chi phí lượt tập. Vẫn xem được khi thiếu điều kiện. Nút khắc phục đưa tới táo, vệt nắng hoặc phòng ngủ, nhớ đúng bài để quay lại.
- **Evolve** hiển thị bậc hiện tại, điều kiện, số còn thiếu và chi phí. Nếu có thể bấm vào dòng thiếu thì chỉ dẫn tới hoạt động liên quan. Không báo hành động đó sẽ tạo dáng gì. Album chỉ chứa ký ức đã xảy ra.
- Mỗi phòng 3D dùng góc chính diện hơi nhìn xuống mặt bàn, hậu cảnh có chuyển động nhỏ. Vuốt nền trống mới xoay nhẹ phòng. Cử chỉ chạm vào đồ vật theo đồ vật đến lúc thả. Bài Slime giữ góc chính diện, camera di chuyển theo bé. Lệnh UI không xuyên xuống thế giới. Portrait điện thoại và tablet, vùng chạm ≥48 px logic, biểu tượng đi cùng phản ứng, tiếng Anh mặc định.
- **Bận** trong 30–60 giây vẫn chăm được một nhu cầu. **Rảnh** trong 3–6 phút đủ chơi hai lượt. Khi các thanh đều tốt, COghe có thể chủ động làm trò hoặc nằm cạnh người chơi, không dựng thêm việc vặt để lấp thời gian.

## 2. Chăm sóc

### Bốn thanh và một lịch sử chung

Các thanh nằm trong 0–100. Lưu số lẻ, chỉ làm tròn khi hiển thị. Sinh hoạt làm hao hụt dần kể cả khi đóng app. Trừ theo thời gian thực một lần khi mở, về Home hoặc đến mốc hẹn. Một lần tập đã bắt đầu được phép hoàn tất. Nếu một điều kiện không đạt vì số lẻ, UI phải hiện thiếu ít nhất 1 điểm.

| Thanh | Hao mỗi giờ | Mỗi lượt tập tính phí | Hệ quả khi thấp | Đường phục hồi luôn có |
|---|---:|---:|---|---|
| No | 3 | −4 | Dưới 25 không vào tập, bụng reo, hai râu chỉ vào bếp | Táo miễn phí +35 |
| Sạch | 1,5 | −3 | Dưới 35 lấm bụi và hắt hơi ở nhà. Vẫn tập được | Ngâm rồi xoa, xả và lau lên 100 |
| Năng lượng | 1 | −12 | Dưới 12 không vào tập, gục dần, thở phồng xẹp | Nắng tối đa +20 mỗi đợt, trần 80, tối đa 40 mỗi chu kỳ 24 giờ. Ngủ đủ lên 100 |
| Vui | 2 | 0 | Dưới 40 ít chủ động, dưới 20 cần trấn an nếu muốn phối hợp tốt | Vuốt an ủi +20, một trò hoàn chỉnh +40 |

Đủ tập khi Lv và bài đã mở, thức, hết kiệt sức, No ≥25 và Năng lượng ≥12. Đủ sức tiến hoá khi thức, ở nhà, hết kiệt sức và **cả bốn thanh ≥60**. Sạch và Vui có vai trò rõ trong việc lớn lên nhưng không buộc người chơi làm đủ bốn việc trước mỗi lượt.

### Điểm trưởng thành

Mỗi thanh có một bộ đếm riêng cộng lượng phục hồi thật sau khi chặn ở trần. Mỗi 30 điểm hồi cho +10 XP. Giữ phần lẻ từ 0 đến dưới 30. Tối đa hai lần thưởng XP cho mỗi thanh trong 24 giờ trượt. Nếu đã hết lượt, bỏ phần nguyên vượt, vẫn nhận chăm và phản ứng đầy đủ. Ngủ và phơi nắng cùng tính vào Năng lượng. Lặp thao tác khi đã đầy, bấm nhầm, mở cửa hàng, hoàn thành quảng cáo hay thắng một bài tự nó không tạo XP chăm sóc.

Ví dụ, ăn táo khi No 45 cho +35 thật, thưởng 10 XP và còn 5 điểm lẻ. Bánh dâu +75 khi No 80 chỉ tính +20. Người thường chăm sớm vẫn được cộng dồn. Mỗi mốc XP có phản hồi nhỏ, không che nhân vật. Lv1 = 0 XP, Lv2 = 10, từ Lv3 cần tổng `30 + 40 × (Lv − 3)`. Lên Lv không tiêu XP, lột xác không đặt lại Lv.

**Thưởng luyện tập từ E2.** Mỗi lượt thắng đã nhận thưởng cộng 2 XP trưởng thành nếu còn một trong bốn suất. Từng suất mở lại sau đúng 24 giờ tính từ lúc nhận, kể cả offline. Không đặt lại lúc nửa đêm. Trước E2, ở chế độ tập thử miễn phí, khi thua, bỏ lượt hay nhấn Retry đều không cộng XP tập. Nếu thử lại và thắng thì nhận đúng một phần thưởng cho mã lượt. Chơi lại bài gốc trong lượt đã trả phí vẫn hưởng cùng quy tắc. Hết bốn suất vẫn nhận toàn bộ phần thưởng còn lại. Ở E9 còn XP, điểm môn và Drops. Cùng một cấp mở đồ chơi và bài mới dù lần cộng cuối đến từ tập hay chăm.

Training bay hiện số suất, sau đó đếm tới suất gần nhất. Bảng thắng chỉ ghi XP thực nhận. XP, ví, sao, thời điểm cấp và trạng thái lượt ghi trong cùng giao dịch. Hồ sơ v6 thêm bốn mốc thưởng, thời điểm dùng nắng đầu tiên và lượng thực hồi. Hồ sơ v1–v5 nhận hạn mức mới đầy đủ. Giữ kỳ, điểm và hình thái cũ, không truy lĩnh thưởng của các trận trước.

### Bếp · ăn có khẩu vị

Bàn bếp bằng sứ ấm, tủ kính, cây nhỏ và một đĩa thức ăn. Kéo thức ăn tới gần, mắt nhìn, miệng vươn ra, nuốt rồi diễn. Thả ngoài tầm trả về đĩa. Khi No ≥90, bé lắc đầu, xoa bụng và đẩy đĩa nhẹ về phía chủ. Kiểm tra trước khi mua và lúc nuốt. Chỉ trừ một lần khi được ăn. Món còn trong kho giữ nguyên nếu bé từ chối.

| Món | Lv / Drops | No | Phản ứng thiết kế |
|---|---|---:|---|
| Táo | 1 / miễn phí, không hết | +35 | Ngoạm giòn, hai má tròn, thổi hạt lên thành ngôi sao |
| Bánh táo | 3 / 2 | +50 | Nhắm mắt, quấn râu quanh bánh hoặc ôm bằng hai bên má |
| Kẹo cay | 6 / 3 | +55 | Phồng đỏ, hai cột hơi nhỏ rồi cười |
| Kem | 9 / 3 | +60 | Đông lại một nhịp, rung như thạch |
| Kẹo chanh | 12 / 4 | +65 | Mặt dúm, bật thành giọt tròn rồi nở lại |
| Bánh dâu | 17 / 5 | +75 | Nặn tim từ kem, trượt một vòng quanh đĩa |

Giá thử dùng tiền kiếm trong game. Cùng một món có ít nhất hai cách ăn theo hình thể. Dùng hành vi bắt, kéo gần hoặc tự đút làm dấu nuôi. Táo miễn phí cũng tạo được mọi dấu đó. Không bán riêng cơ thể đẹp.

### Phòng tắm · đúng thứ tự, dễ thao tác

Trong buồng rửa của phòng thí nghiệm, camera đưa bé lại gần. Kéo dụng cụ đang sáng hoặc bắt đầu ngay trên người bé. Các điểm tiếp xúc bám theo đầu và thân khi bé cựa mình. Chỉ cần chăm phần thân chính nhìn thấy được, kể cả khi bé đã có gạc, vây hay xúc tu.

| Bước | Thao tác | Phản ứng của COghe |
|---|---|---|
| Ngâm | Giữ vòi hoặc Hold to fill tổng cộng 1,55 giây. Nhấc tay giữ mực nước trong phòng. | Bé ngâm 1,16 giây rồi thành bồn hạ xuống cho người chơi chạm vào thân. |
| Xà phòng | Xoa qua trán, má, hai bên thân và chân. Giữ yên miếng xà phòng không tăng lượng bọt. | Bé cười nhột, nghiêng theo tay. Bọt trắng xanh kết thành cụm trên da. |
| Xả nước | Giữ vòi sen và di ngang trên đầu bé. Chỗ nào có nước chảy qua thì bọt trôi xuống và để lại giọt nước. | Bé khép mắt, phồng má và ngẩng lên hứng nước. |
| Lau khô | Rê khăn qua các giọt nước trên cả hai nửa thân. Luôn tính kết quả đúng một lần. | Bé dụi vào khăn, giũ mình, nhún lên rồi cười lim dim. Ánh sáng lướt trên da. |

Mỗi bước có thanh tiến độ riêng. Nhấc tay khi đang tắm vẫn giữ phần đã làm trong phòng. Khi rời phòng hoặc mở lại game, hồ sơ lưu các vùng đã xoa, xả hoặc lau. Nếu chưa xoa được vùng nào, cần ngâm lại. Hồ sơ đang tắm dở tiếp tục đúng bước. Chỉ sau khi lau khô mới tăng Sạch lên 100. Điểm trưởng thành phụ thuộc lượng sạch phục hồi và giới hạn sẵn có trong ngày. [Xem bản chạy trong Unity](../Docs/Verification/COghePetLife/OrbitTraining/review.html).

### Phòng ngủ và sân nắng · cùng một thanh, hai cách sống

**Ngủ.** Kéo chăn và tắt đèn để bắt đầu một giấc 60 phút. Lưu thời điểm kết thúc kể cả offline. Đóng app, chuyển nền và chạm nhẹ không đánh thức. Khi muốn chơi, hiện thời gian còn lại cùng hai lựa chọn “Let sleep” và “Wake up”. Xác nhận dậy sớm làm mất toàn bộ phần hồi của giấc đó, không xóa năng lượng vốn có ngoài hao tự nhiên. Đến hạn, hồi lên 100 một lần rồi tính hao thời gian còn lại. Đồ chơi và bài tập chỉ được dùng khi thức.

**Tua nhanh.** Đề xuất một quảng cáo thưởng tự chọn hoàn tất giấc thường nếu được phép và có quảng cáo sẵn. Chỉ chốt khi nhận thưởng cho đúng mã giấc. Khi quảng cáo lỗi, bị đóng sớm hoặc mất mạng, đồng hồ vẫn chạy. Giấc đã tự hoàn tất không trả thêm. Giữ nguyên giới hạn tuổi và quyền riêng tư của bản nền. Ẩn lựa chọn khi không đủ điều kiện. Không dùng quảng cáo rút ngắn quá trình phục hồi kiệt sức.

**Nắng.** Người chơi giữ và kéo bé theo vùng sáng. Đủ 12 giây tích luỹ thì hồi tối đa 20, dừng ở 80 năng lượng. Nhấc tay hoặc rời vệt sáng sẽ dừng tính thời gian. Chỉ đứng yên trong phòng không tiêu hạn mức. Trong 24 giờ từ lần hồi dương đầu tiên, nắng chỉ bù tối đa 40 điểm thực. Ví dụ từ 75 lên 80 chỉ tiêu 5, còn 35. Hết chu kỳ thì đợt hồi dương tiếp theo bắt đầu chu kỳ mới. Ngủ, đổi ngày, tiến hoá, đóng và mở game không làm mới trước hạn. Khi đèn hết hoặc số điểm còn lại không đủ giúp bé đạt ngưỡng vào bài, chạm Energy dẫn đến Sleep pod. Nắng và giấc ngủ vẫn ảnh hưởng tới sắc tố theo lượng hồi thật của kỳ.

**Màu da.** Ánh nắng làm viền da ấm ngay. Màu lâu dài phụ thuộc tỷ lệ năng lượng hồi thật từ nắng so với giấc ngủ trong kỳ. Thích ngủ thì thiên lạnh, thích chạy theo nắng thì thiên ấm. Lớp nhuộm của người chơi luôn tách khỏi màu gốc. Thay đổi màu hiện tại không tiết lộ kết quả tiến hoá.

### Phòng chơi · bé biết rủ, biết dỗi, biết nhớ

Từ đầu có bóng và vuốt ve. Mỗi lần chơi 10–30 giây. Được tính khi hai bên đã có phản hồi, không cần thắng. Chạm lặp vào vật đang diễn không trả thêm lần. Khi Vui đầy, vẫn chơi được. Thứ bé ghi nhớ là cách hai bên từng chơi.

| Món | Cách có dự kiến | Hai người chơi thế nào | Ký ức có thể trở lại |
|---|---|---|---|
| Bóng | Lv1, tặng | Ba cú lăn sệt hoặc búng bổng | Bên đón quen, độ cao, lần hụt ngộ nghĩnh |
| Trống | E1 hoặc Lv4, tặng | Gõ hai nhịp, bé đáp một nhịp | Nhịp chào lúc chủ trở về |
| Kèn | Lv7, 8 Drops | Kéo qua ba phím, bé ngân theo | Đuôi ngân theo quãng ngắn hay dài |
| Bong bóng | E2 hoặc Lv10, tặng | Chạm giữ để thổi, buông để đỡ | Bé đẩy một bóng đến sát ống kính |
| Con quay | Lv14, 10 Drops | Quệt cho quay, chạm để bé bắt chước | Hướng xoay khi vui |
| Hộp nhạc | Lv18, tặng | Lên dây, vuốt bé theo nhịp | Giai điệu trước giấc ngủ |
| Múa bóng đèn | Lv24, 14 Drops | Rê đèn cho bé nặn hình theo bóng | Hoa văn nó thích phô trên tường |
| Vẽ đôi | Lv34, tặng | Vẽ một nét, bé hoàn thành nét đối xứng | Một nét ở trang album, lưu loại nét thay vì đường tay |
| Dàn nhạc tí hon | Lv44, 20 Drops | Xếp thứ tự trống, kèn, ngân, chơi lại | Nhạc chào sau E7 |

Dùng lại trò “Hiểu COghe” dưới dạng lời mời tự nguyện. Đoán sai thì bé diễn rõ hơn. Không khóa hành trình sau một bài đoán cảm xúc.

**Ảnh hưởng lên điều khiển.** Vui ≥40, bé chủ động vào vị trí và có gợi ý phụ. Vui 20–39, bé nhìn đi chỗ khác, người chơi tự căn nhịp, mất một gợi ý phụ như dấu báo điểm tiếp đất, vẫn có chỉ dẫn thao tác cơ bản. Dưới 20, bé có thể dỗi, làm rơi bóng hoặc nghịch khăn trước lượt. Cho vuốt dịu ngay tại sảnh hoặc bỏ qua và tự chơi. Dấu nhắm cốt lõi, hướng kéo, lực, thời điểm nhận chạm và cửa sổ thành công luôn giữ nguyên. Không giật tay, không tự hủy cú kéo, không phá bài đang chạy. Tắt cơn bực khoá input cũ trong lượt Pet.

### Khi kiệt sức

Kiểm tra **đồng thời** thời gian từ lần chăm hữu ích cuối ≥72 giờ và ít nhất hai thanh bằng 0. Chăm hữu ích là hành động thực sự hồi một thanh, hoặc một trò chơi trọn vẹn cùng bé. Chỉ mở app không tính. Giấc chủ động tính từ khi đắp chăn nếu ngủ trọn, không tạo lần chăm mới ở mỗi lần mở lại. Đếm thời gian thực, xử lý mốc kết thúc giấc trước khi xét cạn thanh.

1. **Phiên 1.** Bé cuộn tròn, vẫn nhận biết chủ. Đưa táo miễn phí cho tới No ≥60, vuốt an ủi và đắp khăn. Bé níu ngón tay rồi ngủ. Lưu trạng thái phục hồi và mốc trở lại sớm nhất sau 60 phút. Khóa tập và tiến hoá. Có thể xem album. Không mất vật phẩm, kỷ niệm hay XP.
2. **Khoảng nghỉ.** Không thể đánh thức, mua lượt bỏ qua hay xem quảng cáo để bỏ qua. Đóng game an toàn. Sau một giờ hồi Năng lượng lên 100 một lần. Bé chờ một lượt chăm thứ hai, không tự mở sảnh tập.
3. **Phiên 2.** Khi trở lại hoặc tiếp tục trong cùng app sau mốc giờ, tắm xong và chơi một lượt. Sau cả hai việc, thanh nào còn dưới 60 thì bù ngay bằng chăm miễn phí. Chẳng hạn Vui có thể còn 58 sau khi chơi, vuốt thêm một lần là đủ. Nếu về muộn, dùng táo và phơi nắng khi cần. Bé đón lại đồ chơi quen, mở tập. Nếu năng lượng xuống dưới 60 khi chờ ở phiên 2, bé có thể ngủ thêm một giấc. Giữ cờ đã tắm và đã chơi. Không bắt đầu lại phiên 1 vì về muộn. Tiến trình hai phiên lưu qua đóng/mở ứng dụng.

Không gieo cảm giác tội lỗi. Lời mời “A little care?” kèm hành động cụ thể. Ngày bận chỉ cần một cử chỉ chăm thực sự là có ý nghĩa.

### Sau buổi đầu

Từ E2 đến E8, bong bóng ở Home hiển thị đích và số lượt thắng đã có trong kỳ. Ưu tiên phục hồi và nhu cầu dưới 60. Nếu còn thiếu lượt thắng hoặc tổng điểm, người chơi được tự chọn môn. Khi đã đủ hai mục này, chạm lời mời sẽ đưa thẳng tới môn dưới sàn có điểm thấp nhất. Các dòng chỉ số trên màn tiến hoá cũng dẫn tới đúng môn. Mở danh sách bài chưa trừ năng lượng.

Nếu chỉ còn thiếu cấp chăm, Home đề xuất một hành động có thể cộng XP. Bảng Care hiển thị phần còn thiếu đến lần thưởng tiếp theo theo lượng thực hồi. Mỗi nhu cầu có hai lượt 10 XP trong 24 giờ liên tục, mỗi lượt cần 30 điểm hồi. Khi đã hết lượt, hiển thị số giờ hoặc phút còn đợi. Khi ngủ xong lúc app ở nền hoặc đang hỏi đánh thức, cập nhật đúng trạng thái tỉnh hoặc phiên hồi sức thứ hai.

## 3. Luyện tập

**Mỗi trò cần tới thân mềm.** Nếu thay COghe bằng một viên bi mà vẫn chơi giống hệt, phải tìm lại vai trò của bé. Thời lượng mục tiêu 25–60 giây cho bài cơ bản, 60–90 giây cho bài phối hợp. Dạy một động tác, cho lặp ở hoàn cảnh khác, sau đó mới ghép. Không cần thắng mọi bài khó để được tiến hoá.

### Bốn môn · 17/12/2026

[Mục tiêu và đường giải của từng bài](../Studies/PetLife/Assets/Training/README.md) · [Hình và video trong Unity](../Docs/Verification/COghePetLife/OrbitTraining/review.html)

| Môn | Học động tác | Kỹ năng kế tiếp | Phối hợp cuối tuyến | Thao tác hạng 1 |
|---|---|---|---|---|
| Sức mạnh | Đẩy lõi theo hướng mũi tên | Đổi phía, nâng tạ, kéo ròng rọc, đẩy trên dốc | Đổi hướng và hãm vừa lực ở mọi trạm | 3 → 4 → 5 → 6 → 7 → 8 → 9 |
| Linh hoạt | Kéo ngược và thả để đáp lên nút mở cửa | Luồn khe, nảy qua đệm, leo giếng, mượn gió để tới các nút trên cao | Đón bục, bắt sao, bù gió đổi chiều và lấy kẹo ở đỉnh | 2 → 4–5 → 6 → 7 → 8 → 9 → 10 → 11 → 12 → 13 |
| Sáng tạo | Ghép vật với bóng | Điền hình, tìm cặp, nhớ mã, xoay nhánh ống | Chuỗi đố kết thúc bằng hai sao sáng đồng thời | 3 → 4 → 6 → 7 → 9 → 12 → 17 |
| Sức bền | Chạm đúng phách | Đổi chân, biến nhịp, nhảy, cúi | Vượt dốc và rào liên tiếp | 4 → 5 → 6 → 7 → 8 → 9 → 10 |

So đường giải tham khảo ở cùng hạng. Mỗi cú kéo thả hợp lệ hoặc lần chạm đúng tính một lượt. Một cú bật có thể nảy nhiều lần, nhấn nút rồi trượt qua cửa. Độ khó còn phụ thuộc diện tích điểm đáp, hướng tiếp cận và cách phối hợp cơ quan. Khi mở một bài mới, yêu cầu đủ cấp và qua các bài trước cùng môn. Bảo toàn lượt đang chơi và quyền vào bài đã thắng của hồ sơ cũ.

### Bảy phòng kính, sau đó ba bài bệ di động

Bản thử dùng bảy bài kéo thả từ hồ sơ [Slime trên main tại 8223e30e](https://github.com/aurora-teamplayer01/GravityBox/tree/8223e30e9354100915e439121fa9e1d95ab98720/Docs/LevelDesign/COghe/SlimeTrial). Mốc mở theo [điều kiện của môn Linh hoạt](../Studies/PetLife/Assets/Model/PetLifeModel.cs).

**Phòng 1–7.** Giữ S1 → **S5 nhiều khe ở vị trí hai** → S6 → S13 → S4 → S11 → S18. Khi COghe bám kính, người chơi kéo ngược hướng muốn bật rồi thả. Bé bay liên tục theo lực, trọng lực, gió và va chạm. Bỏ bước dừng giữa không trung để ngắm lại. Chỉ cần kéo lần tiếp theo khi bé đã bám được. Camera giữ yên lúc ngắm, sau khi thả sẽ theo bé bay, rơi và đổi hướng. Giảm chuyển động bỏ phần đón trước quỹ đạo.

S1 dạy người chơi dùng thân bé nhấn nút vàng trên sàn. Nút lún và chuyển xanh ngọc, cửa trượt mở. S5 giữ ba khe hẹp nguyên bản. Từ S6, nút sáng kế tiếp dẫn bé từ vách lên trần rồi xuống bệ. Hụt thì tìm đường quay lại, các nút đã nhấn vẫn sáng. S13 đòi hỏi đổi hướng giữa các bậc có mặt dưới trơn. S4 cho leo giếng bằng cách bật chéo từ vách này sang vách kia. Hai phòng sau kết hợp bậc, nút và gió ngang hoặc gió nâng. Độ khó đến từ cách đặt cơ quan trong không gian.

**Bài 8–10.** Kéo ngang và thả để nhảy lên bục trượt. Camera đi theo từng cú nhảy, giữ thanh ngắm dưới ngón tay. Drift Pads dạy đón trước vị trí bục. Star Catch thêm sao giữa đường bay. Slipstream thêm gió đổi chiều và thu hẹp dải bám. Nếu trượt mép tím hoặc bỏ lỡ sao, bé trở về bục vừa rời. Đáp đúng ở tầng cuối, viên kẹo bay vào miệng bé. Đây là dấu hiệu hoàn thành, không thêm vật phẩm hay thay đổi chỉ số No.

Ba phòng đầu là phần hướng dẫn. Sau khi chăm đến Lv3, người chơi có thể luyện lại ba phòng ấy và mở S13. Phòng 5–10 yêu cầu Lv14, 17, 25, 25, 34, 44. Các môn khác dùng Lv2, 6, 11, 17, 25, 34, 44. Từ E2, bài thứ hai của môn đã hoàn thành bài đầu mở sớm ở Lv3.

### Chơi lại theo từng bài · 17/12/2026

Độ khó có hai trục độc lập. Cấp chăm sóc và bài tiền đề mở kỹ năng mới. Hạng trong từng bài tạo biến thể của kỹ năng đã học. Có thể chơi Core Push ở hạng 5 rồi thử Switchback lần đầu ở hạng 1. Hạng không thay đổi sức mạnh, lực bật hoặc điều kiện tiến hoá của COghe.

| Đã thắng và nhận thưởng ở đề hiện hành | Lần tới | Phòng Slime | Các bài khác |
|---|---|---|---|
| 0 | Hạng 1 | Thoát đủ 32 hạt | Đề gốc để tập động tác |
| 1 | Hạng 2 | Nhặt 1 sao và thoát | Đổi bên, nhịp đầu hoặc mẫu câu đố |
| 2 | Hạng 3 | 2 sao ở hai đoạn đường | Tăng độ chính xác, bài đôi có thể đổi động tác dẫn |
| 3 | Hạng 4 | 2 vị trí khác và vùng bắt nhỏ hơn | Đổi pha, độ dài hoặc thêm nhánh |
| 4 | Hạng 5 | Bắt 3 sao | Đề khó nhất trong giới hạn của bài |
| Từ 5 | Hạng 5 · Mix | Xoay vòng 8 bộ ba sao cho mỗi phòng | Tiếp tục đổi đề, giữ trần tốc độ và độ chính xác |

Mỗi bài lưu số lượt thắng được nhận thưởng ở hạng hiện hành. Thử lại, tạm dừng và bỏ cuộc không tạo đề mới. Kết thúc cả bài và nhận điểm bổ trợ mới tăng hạng. Trong **Pause → Play original**, chơi bài gốc vẫn nhận đủ tài nguyên và tính lượt tiến hoá, hạng giữ nguyên. Chuyển trong cùng lượt không trừ thêm phí. Không cộng thêm tài nguyên cho sao hoặc hạng. Lưu cũ chỉ có cờ đã qua nên được quy đổi thành một lượt thắng ở mỗi bài có cờ. Lượt đang chơi dở từ bản cũ giữ mục tiêu gốc.

Ở phòng kính, sao nằm trên đường bay, không cản thân và có thể nhặt theo bất kỳ thứ tự nào. Chỉ dẫn ưu tiên nút vàng kế tiếp, sau đó mới tới sao còn thiếu và lối ra. Cửa mở khi đã nhấn đủ nút. Thoát thiếu sao cho phép thử lại miễn phí với số sao đã có hoặc nhận thưởng như bài gốc. Khi thử lại, các nút trở về trạng thái ban đầu. Các bài canh lực, vị trí, nhịp nới vùng trúng sau hai lần hụt liên tiếp tại một trạm. Bài tạo hình cho sửa từng ô và xoay tại chỗ. Không dùng giới hạn giờ, không cộng dồn độ khó do thua.

Mục tiêu khi thử với người chơi là hiểu vì sao phải đổi cách xử lý ở lượt hai, nhận ra ngay vùng có tác dụng và không ngại thử lại sau khi hụt. Theo dõi số lần thử, thời gian hoàn thành, số người tự quay lại và tỷ lệ chuyển về bài gốc theo bài và hạng. Chưa thể kết luận mức độ hứng thú từ lượt chạy máy.

[Xem đối chiếu 31 bài](../Docs/Verification/COghePetLife/OrbitTraining/review.html) · [Thông số và mã bài](../Studies/PetLife/Assets/Training/README.md)

### Cột mốc luyện tập

Từ E2, sau hướng dẫn, Training → Records tách số bài đã thắng khỏi số bài đã đạt hạng 5. Mỗi dòng tổng kết một môn. Chạm để vào bài đã mở có ít lần hoàn thành nhất trong môn đó, theo thứ tự bài khi hoà. Nếu cần chăm, áp dụng điều kiện vào bài như đường thông thường. Đọc từ lịch sử đã lưu, không thêm phí, không cần đạt hạng 5 để tiến hoá. Đủ 31 sao vẫn có thể chơi phối hợp.

### Một lượt được tính như thế nào

1. **Xem bài** miễn phí. Kiểm tra điều kiện lần nữa ở hành động hợp lệ đầu tiên. Ghi mã lượt và trừ No 4, Sạch 3, Năng lượng 12 cùng lúc. Xem hướng dẫn hoặc chạm UI chưa trừ. Thoát trước hành động không mất gì.
2. **Trong lượt**, thử lại cùng bài sau hụt hoặc chọn Retry miễn phí, giữ mã lượt. Chuyển nền rồi quay lại cho tiếp tục từ trạm hoặc đầu bài đã trả phí. Chủ động bỏ bài sau khi đã bắt đầu thì kết thúc mã lượt, không thưởng. Nếu lỗi tải khiến không chơi được thì hoàn phí một lần. Không phát mệt giữa cú đang bay.
3. **Hoàn thành** nhận 4 điểm môn chính, 1 điểm bổ trợ và 5 Drops. Trước E9, mỗi lượt thắng còn cho 1 tinh thạch. Bài gốc chốt bằng một động tác bổ trợ khoảng 5 giây, mặc định luyện môn yếu nhất trong ba môn còn lại. Cho chọn khác trước khi làm. Nếu bằng nhau, ưu tiên thứ tự Mạnh, Linh hoạt, Sáng tạo, Bền. Ví dụ sau khi chui hộp, nén người đẩy cửa mềm hoặc in hình lên bảng. Động tác này luôn hoàn thành được, có trợ giúp, không lấy lại phần thắng. Bài phối hợp cho điểm phụ đúng môn đã công bố.
4. **Nhận thưởng** một lần với mã lượt, kể cả khi đóng app ở động tác cuối. Bài đã thắng vẫn được chơi kiếm điểm ở lượt mới. Không dùng khoá trả thưởng một lần theo mã level cũ. Khi đủ điều kiện, về Home có thể lột xác, không tự biến hình.
5. Ba lượt đầu làm mẫu với mục tiêu lớn. Sau hai lần hụt cùng thao tác, cho xem cử chỉ mẫu, bài S1 có quỹ đạo. Không tự chơi hộ. Bỏ đếm ngược trong các bài học, không xếp hạng bắt buộc.

**Vì sao có điểm phụ?** Nếu chỉ thích bật nhảy, người chơi vẫn tự làm được các bài tập nhỏ để học thêm cách nén, uốn và giữ nhịp. 80% điểm có thể tiếp tục thuộc Linh hoạt. Chơi đa dạng được nhiều cách thể hiện hơn. Không bắt mọi bé tập đều để qua cửa.

## 4. Tiến hoá và kinh tế

**Mỗi hình thể có một quãng đời riêng.** Một lần thắng đủ cho phần tập của E1. Trước E9, bé cần thêm 79 lần thắng ở E8, kể cả khi đã tích dư điểm và tinh thạch. Nhịp tăng dựa trên số lần hoàn thành bài tập, không có đồng hồ bắt chờ giữa hai lần biến đổi.

Để tiến hoá, COghe phải thức, đã hồi phục, ở ngoài lượt tập và có **cả bốn thanh từ 60 trở lên**. Cấp chăm cùng XP, điểm tối thiểu từng môn và tổng bốn môn tính suốt đời. Lượt thắng mới chỉ tính trong kỳ hiện tại. Mỗi lần chốt, trừ đúng chi phí kỳ đó và đưa số lượt trong kỳ về 0. Giữ XP, điểm tập và tài nguyên dư.

**Người chơi phải nhận ra cùng một bé đang lớn.** E1 mới hé lộ mầm và màu. E2 chốt một trong 12 dòng sau những lượt tập tự chọn. Từ E3, dáng cơ thể phụ thuộc cả cách chăm ở kỳ đầu và nền tảng riêng của từng bé. E6 chốt một môn bổ trợ, tạo 36 tổ hợp cơ bản. Đột biến có thể đến một lần ở E5 hoặc E8. Các kỳ cuối phát triển tiếp những phần đã có. Xem [quy tắc tạo hình](pet-life/EVOLUTION.md) và [thử nghiệm cùng gene, cùng điểm, khác thứ tự luyện](../Docs/Verification/COghePetLife/EvolutionAtlas/review.html#compare).

**Điều đáng khoe là cách bé lớn lên.** Chẳng hạn, hai người cùng luyện Sức mạnh mở album cạnh nhau. Một người lật từ trang đôi vai mới nhô lên đến lúc bé chống hai nắm đấm lớn xuống sàn. Người kia khoe đôi càng vươn cao, mở rộng rồi cong ngược. Nhìn bóng ở E9 phải phân biệt được hai bé. Lần ngược về E2 phải thấy mầm của chính đặc điểm đó. Xem [quy tắc tạo dáng](pet-life/EVOLUTION.md#một-cá-thể-đi-suốt-chín-lần).

| Đích | Lv | XP tổng | Sàn mỗi môn | Tổng bốn môn | Thắng mới | Drops | Tinh thạch | Ngày mẫu | Dấu hiệu để đội thiết kế đối chiếu sau khi mở |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---|
| E0 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | Giọt mực sơ sinh với hai tua cảm giác |
| E1 | 3 | 30 | 0 | 5 | 1 | 3 | 1 | 1 | Lộ khung thân và thế đứng đầu tiên |
| E2 | 3 | 30 | 0 | 15 | 2 | 6 | 2 | 1 | Nhú bộ phận đặc trưng hoặc bắt đầu nở khối thân |
| E3 | 6 | 150 | 2 | 50 | 7 | 21 | 7 | 3 | Mầm dài ra, thấy rõ hơn hướng vươn của chi hoặc dáng vai |
| E4 | 11 | 350 | 6 | 120 | 14 | 42 | 14 | 6 | Phân biệt rõ hơn dáng vươn cổ, xoè ngang hoặc tì thấp |
| E5 | 17 | 590 | 11 | 230 | 22 | 66 | 22 | 12 | Nét chính sang bậc hai nếu có. Khối thân tiếp tục phát triển |
| E6 | 25 | 910 | 19 | 390 | 32 | 96 | 32 | 20 | Một số bé nhú thêm nét phụ phù hợp với cơ thể và cách tập |
| E7 | 34 | 1270 | 30 | 610 | 44 | 132 | 44 | 31 | Thân trưởng thành hơn, tư thế nhấn vào nét chính |
| E8 | 49 | 1870 | 45 | 905 | 59 | 177 | 59 | 46 | Nét chính sang bậc ba nếu có. Dáng mở rộng hoặc vươn cao |
| E9 | 70 | 2710 | 65 | 1300 | 79 | 237 | 79 | 65 | Dáng trưởng thành phô trọn nét riêng. Có bé đồ sộ nhờ vai và giáp, có bé xoè tới bốn cặp vây |

**Tương thích.** Khi nạp hồ sơ v1/v2 đã đạt ít nhất E2, giữ bảng ngưỡng cũ đến E9 để bảo toàn chi phí và số lượt còn lại. Hồ sơ E0 và E1 chuyển sang bảng mới. Tặng bù đồ chơi của kỳ đã qua, giữ nguyên ví, lượt đang chơi và ký ức. Lưu v3 ghi lại lựa chọn bảng.

**Nhịp tham chiếu.** Cột ngày lấy từ [mô phỏng](pet-life/CHECKS.md#nhịp-luyện-tập-và-nghỉ) hai phiên cách nhau 12 giờ, mỗi phiên thắng hai lượt, chăm miễn phí, cho bé ngủ sau phiên cuối và tiến hoá khi đủ. Từ E0 đến E9 cần tối thiểu **260 lượt thắng** theo bảng mới. Thắng đều 3–4 lượt/ngày cho kết quả khoảng **65–87 ngày**. Thiếu XP, bỏ lượt, thiếu điểm một môn hoặc tiêu vào quỹ có thể kéo dài thời gian này.

**Ví tiền.** Một lượt thắng trước E9 có giá trị 5 Drops và 1 tinh thạch. Hệ thống để dành 3 Drops trong số đó tới khi đủ chi phí kỳ tới. Thắng 260 lượt thu 1.300 Drops và 260 tinh thạch. Chín lần biến đổi tiêu 780 Drops và 260 tinh thạch, còn 520 Drops nếu chưa mua gì. Số tinh thạch cần cho từng kỳ bằng số lượt thắng mới của kỳ ấy. Kiểm tra cả hai điều kiện để người chơi không thể dùng số dư cũ bỏ qua giai đoạn tập.

**Giữ bí mật.** Màn tiến hoá chỉ hiện COghe hiện tại, các ngưỡng, số đã đạt và chi phí. Khi đủ, giữ “Hold to evolve” một giây. Game kiểm tra lại, lưu giao dịch rồi mới chạy [hoạt cảnh nở trứng](pet-life/EVOLUTION.md#4-đạo-diễn-lần-lột-xác). Bỏ qua hoặc xem lại từ album không làm đổi kết quả hay trừ tiền lần nữa.

**Chân dung trong Album.** Mở máy ảnh ở trang đã đạt. Chọn Solo hoặc Then & now để đặt một kỳ trước bên cạnh kỳ đang xem. Vuốt để xoay cả hai. Hình thái, màu gốc, thời gian và dải chấm môn trội lấy từ hồ sơ. Khi có màu nhuộm khác màu tự nhiên, có thể đổi cách hiển thị mà không đổi bản lưu. Save photo chỉ lấy vùng chân dung 2:3, loại điều khiển và mã cá thể. Người chơi quyết định có đem ảnh đi khoe hay không. [Ảnh chụp và cách kiểm tra](../Docs/Verification/COghePetLife/GrowingTogether/review.html).

**Dữ liệu cũ.** Giữ kỳ đã đạt, điểm, ví, số lượt trong kỳ và các trang album của hồ sơ Pet Life hợp lệ trên máy. Mốc mới áp dụng từ lần tiến hoá tiếp theo. Một bé đã ở E8 vẫn ở E8 dù chưa đạt ngưỡng mới của E8. Ngoại hình trên trang cũ dựng theo gen đã lưu với bộ chi tiết mới. Không cần kết nối mạng.

**Sau E9.** COghe ở lại hình thái trưởng thành. Người chơi vẫn có thể chăm, tập, nhuộm màu và xem lại album. Mỗi lần thắng tiếp tục cộng 4 điểm môn chính, 1 điểm môn phụ và 5 Drops. Dừng cấp tinh thạch và trích quỹ. Bảng E9 mở thẳng ảnh đôi, Album và thành tích. Nếu bốn nhu cầu đã ổn, lời mời ở Home mở lại khoảnh khắc bé lớn lên.

## 5. Những điều còn cần chứng minh với người chơi

**Buổi đầu.** Đo từ lúc mở game tới cuối hoạt cảnh E1, E2. Ghi riêng số lần thử lại, số người biết chơi quà vừa mở và số người nhận ra đặc điểm mới khi bỏ nhãn cấp. Kiểm tra họ có tìm thấy nút xem lại và hiểu rằng xem lại không tốn tài nguyên.

**Nuôi lâu dài.** Đặt các bé cùng môn cạnh nhau, giấu màu, nhãn tuổi và hiệu ứng. Chủ có nhận ra bé nhà mình trong nhóm? Nhìn hai dáng E8 và E9, họ có chỉ được dáng lớn hơn và chi tiết khiến họ muốn khoe? Thử cả dáng chỉ hai mắt với bộ vai lớn, dáng có một chi nổi bật và dáng pha trộn. Dùng lịch tập một môn, đổi môn giữa chừng và hồ sơ từ bản cũ. [Bảng kiểm](pet-life/CHECKS.md) tách các phép tính đã chạy khỏi trải nghiệm cần quan sát.

**Câu hỏi khi xem buổi thử.** Nếu giấu các con số, người chơi có đọc được COghe đang cần gì? Sau khi lớn, họ có tự tìm món đồ muốn thử lại? Khi đưa ảnh cho bạn, họ nói về màu da hay kể một chuyện hai đứa đã cùng làm? Câu trả lời quyết định đợt tiếp theo ưu tiên thêm đồ, thêm trò hay làm lại dáng.
