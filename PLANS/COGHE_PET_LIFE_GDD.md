# COghe · Nuôi một sinh vật biết nhớ

**[Magnet Lab · Campaign C31–40](../Docs/LevelDesign/COghe/PetMagnet/README.md)** · [Ảnh trong game](../Docs/Verification/PetMagnet/review.html) · [Kiểm chứng](../Docs/Verification/PetMagnet/README.md). Mười phòng mới dùng lực hút và đẩy theo vị trí từng hạt. Ba phòng có hai đường in dấu. Bốn phòng có nước dâng, dòng ngược và cá tuần tra.

**[Thiết kế Campaign C21–30 · Kho hình dạng](../Docs/LevelDesign/COghe/PetFoundry/README.md)** · [Duyệt từng phòng](../Docs/LevelDesign/COghe/PetFoundry/review.html) · [Booster miễn phí từ C03](../Docs/LevelDesign/COghe/PetFoundry/EARLY.md) · [XP tăng theo phòng, chơi lại nhận ⅓](../Docs/LevelDesign/COghe/PetFoundry/BALANCE.md). Đã có trong Pet Life. [Bản chơi và kiểm thử](../Docs/Verification/COghePetLife/Foundry/README.md) · [Cơ quan trong Unity](../Docs/LevelDesign/COghe/PetFoundry/MECHANISMS.md).

[Bản chơi Unity và hướng dẫn thử](../Docs/Verification/COghePetLife/README.md) · [Ảnh trong game](../Docs/Verification/COghePetLife/review.html)
**Campaign 1.9** · [Cư dân phòng kính và thưởng sao](../Docs/Verification/COghePetLife/Reef/README.md) · [Bản thử C11–C20](../Docs/Verification/COghePetLife/FloodLab/README.md) · [Tài liệu thử Campaign và phần thưởng](../Docs/Verification/COghePetLife/Campaign/README.md) · [Kế hoạch C11–C40](pet-life/CAMPAIGN_EXPANSION.md)

**Game Design Document 1.9 · 22/12/2026 · Nhánh `codex/coghe-pet-life` · Nền phát hành `5bdd3701`**

**Phụ lục ngày 22/12/2026** · [Kế hoạch kiếm tiền 02 và trợ lực theo phòng](pet-life/campaign-ads/PLAN.md) · [Mô phỏng dùng offline](pet-life/campaign-ads/COghe-Campaign-Ads.html) · [Cửa hàng, giá thử và Studio Club](pet-life/MONETIZATION.md). Các đề xuất này chưa thay đổi luật của bản chơi 1.8.

> Hai đứa mình đều cho COghe tập đẩy lõi. Con của bạn vừa phá vỏ đã giương đôi càng lên cao. Con của mình chống hai nắm tay to tướng xuống đất rồi ngẩng lên. Nhớ hồi hai tay nó còn bé xíu, phải tì cả cằm xuống mới đứng vững.

Đích thiết kế là để người chơi kể được một chuyện tương tự về **con của mình**. Bằng chứng tốt nhất là hai người nuôi cùng một giống, đến cùng cấp, cùng thích một môn, nhưng nhận ra đúng bé của mình khi bỏ màu, tên và mũ.

**Phạm vi tài liệu.** Bản thử Unity [Pet Life](../Studies/PetLife/Assets) có vòng chăm sóc, bốn môn tập, mười lần tiến hoá và album cục bộ. Mục 4 ghi luật và chi phí trong bản thử. Thời lượng buổi đầu, nhịp nuôi dài hạn và các tình huống minh hoạ là mục tiêu cần kiểm chứng với người chơi. Tên thương mại còn mở.

| Quyết định | Luật sản phẩm |
|---|---|
| Một thú cưng đồng hành | Nuôi một cá thể từ E0 mới nở qua **10 lần** lột xác E1–E10. E1 khoảng phút 5, E2 khoảng phút 12 với lịch mẫu, E10 khoảng ba tháng nếu thắng bốn lượt mỗi ngày. Sau E10 giữ nguyên bé |
| Ngày bên COghe | Bắt đầu ở Day 1. Mỗi giấc ngủ trọn vẹn mở một ngày mới, hồi đầy năng lượng và cấp lại một lượt phơi nắng. Mốc ngày bắt đầu ảnh hưởng đến tiến hoá từ E3 |
| Bí mật tuyệt đối | Trước khi xác nhận chỉ hiện điều kiện đã đủ hoặc đang thiếu. Không hình bóng, phần cơ thể sắp mọc, bảng dự đoán, tên họ hoặc gợi ý kết quả |
| Vắng chủ | Vắng chăm ≥72 giờ **và** ít nhất hai chỉ số về 0 thì kiệt sức. Hai lần chăm miễn phí cách nhau ≥60 phút để trở lại. Giữ cá thể, đồ, điểm và ký ức |
| Hình dáng | E1 định hình khung thân. Qua từng lần lột xác, bé lớn dần theo khung ấy, mang dấu của bốn môn và cách chăm. E9–E10 phô rõ nhất nét riêng từ nhỏ. Có thể nhuộm lại màu. Chơi offline, hai cá thể vẫn có thể giống nhau |
| Cơ thể mới | Có hành động mới ở nhà, biểu diễn riêng trong bài tập. Lực, khối lượng và va chạm của bài tập giống nhau với mọi hình thái |
| Thoát hộp | Chọn từ **20 màn Slime kéo thả S1–S20**. Không đưa 65 màn Spatial vào game nuôi pet. Nhánh phát hành cũ giữ nguyên |
| Hình ảnh | **COghe Lab**. Thân mực đen trong buồng kính, mắt sáng, nanh và lưỡi. Hình thái trưởng thành có thể nổi bật nhờ khối thân, một đặc điểm riêng hoặc hai đặc điểm phối hợp. Một đến năm mắt đều là kết quả hợp lệ ở E10 |

[Bản chạy phòng thí nghiệm](../Docs/Verification/COghePetLife/review.html) · [Quy tắc biến hình và cách thử](../Docs/Verification/COghePetLife/Lab/README.md). Bối cảnh mới thay thế Đèn vực sâu cho Pet Life. Giữ cùng hệ hạt, nhánh di truyền và mười lần tiến hoá. [Đề xuất cũ](pet-life/ABYSS.md).

Luật cân bằng hiện tại nằm trong [PetLifeModel](../Studies/PetLife/Assets/Model/PetLifeModel.cs). Đối chiếu bằng [mô phỏng luyện tập và giấc ngủ](../Tools/Tests/PetTrainingEconomy.cs) cùng [kiểm thử buổi đầu](../Tools/Tests/PetGlassIntro.cs). Xem thêm [thiết kế cơ thể và album](pet-life/EVOLUTION.md). Các đề án cũ và mô phỏng trong thư mục `pet-life` giữ làm tư liệu cho các bản trước.

## 1. Một ngày bên COghe

**Lần mở đầu.** Sau bước chọn nhóm tuổi, người chơi xem [Tín hiệu đầu tiên](../Docs/Verification/COghePetLife/FirstContact/FirstSignal.mp4). Một vật thể lướt qua thung lũng, rơi xuống và mở ra sáu cánh. COghe ngập ngừng rồi chủ động nhảy lên tay nhà khoa học. Cô mỉm cười, đưa bé về phòng lab và nghiêng bàn tay cho bé trượt vào ống nghiệm. Khi lọt qua vành kính, bé thu lại thành giọt mực. Máy quét làm lộ đôi mắt. Bé ở trong ống, chào, lè lưỡi và nhảy tại chỗ. Skip chỉ bỏ phim. Một lần chạm mới ở lời mời mới khiến bé phóng qua cổng. Lần chạm này không truyền thành lực phóng trong phòng kính. Sau ba lần thoát, chính nhu cầu của bé dẫn người chơi tới phần chăm sóc.

**Dựng cảnh.** Phần truyện không lời, chạy bằng Unity với cùng cá thể E0. Từ 0 đến 2,15 giây là cảnh rơi. Đến 5,8 giây khoang mở, bé bật lên. Đến 8,16 giây cô và bé làm quen. Đến khoảng 10,84 giây camera đi theo giọt mực qua vành ống vào buồng kính. Bé chờ vô hạn trong ống. Sang C01, bé rơi xuống sàn bằng mô phỏng vật lý, nảy lên rồi bám. Chỉ nhận kéo khi đã chạm đất ổn định. Chế độ giảm chuyển động đi thẳng tới lời chào. Hồ sơ đã chơi tiếp tục theo tiến độ đã lưu.

**Mỗi lần trở về.** Camera ngang tầm mắt. COghe nhận ra người chơi, nhìn về một đồ vật cụ thể hoặc tự nặn hình thứ mình cần. Chạm vào hình để mang nó tới đúng phòng. Sau khi được chăm, nó tự chọn một cách đáp lại trong 1–2 giây. Người bận có thể dừng ở đây. Người muốn chơi lâu hơn đi tập, lấy tinh thạch, trở về với một cử chỉ vừa học.

**Mỗi lần lớn.** Đủ điều kiện chỉ làm nút tiến hoá sáng lên. Người chơi chọn lúc lột xác, thử lại một trò cũ bằng cơ thể mới rồi mở trang ký ức vừa ghi. Đây là lúc cả ba phần chạm nhau.

### Buổi đầu tiên theo đồng hồ của người chơi

**Ý đồ.** Người chơi biết cách giúp COghe trước khi học cách nuôi bé. Mỗi cảnh chỉ giới thiệu một thao tác. Khi người chơi thử điều khiển ở phòng 4, sự thay đổi trong hành vi có nguyên nhân trực tiếp từ ba phòng trước. Bé thể hiện nhu cầu qua nét mặt, động tác và hình táo. Kết thúc phần chăm là cơ hội chơi tiếp đúng căn phòng vừa bị chặn.

| Đồng hồ mẫu | Hành động | Phản hồi và tính năng mở ra |
|---|---|---|
| 0:25 | Xem phim hoặc bỏ phim, chạm ở lời mời | Bé rơi xuống sàn Glass House. Các mục nhà, cửa hàng và tiến hoá chưa xuất hiện |
| 1:10 | C01 · Bật lên nút vàng rồi qua cửa | +3 XP. No 45 → 38, Năng lượng 90 → 88 |
| 1:55 | C02 · Luồn qua khe | +6 XP. No 38 → 31, Năng lượng 88 → 86 |
| 2:40 | C03 · Chạm các chốt qua nhiều bề mặt | +15 XP, tổng 24. No 31 → 24, Năng lượng 86 → 84 |
| 3:15 | Thử C04, về bếp cho ăn | Bé lắc đầu báo đói. Táo đầu +55 No. +2 XP, tổng 26 |
| 4:00 | Ngâm, xoa, xả và lau | Sạch 42 → 100. Tổng 28 XP |
| 4:30 | Tung hoặc lăn bóng | Vui 45 → 85. Tổng 30 XP, Lv3. Quà khởi đầu gồm 5 Drops, 1 tinh thạch và 5 điểm nền chia 1/2/1/1 |
| **5:00** | Giữ để lên E1, xem hoạt cảnh | Chi 3 Drops và 1 tinh thạch. Mở C04, bốn nhóm tập và trống |
| 5:46 | Gõ hai nhịp cho bé đáp lại | Vui 100. Có thể chọn C04 trước hoặc sau lượt tập đầu |
| 8:10 | C04 và một bài tự chọn, mỗi lượt 72 giây | C04 +21 XP. Bài tập đầu cho 2 đơn vị. Tổng 51 XP, 15 điểm tập, 12 Drops và 2 tinh thạch. Năng lượng 84 → 72 |
| 10:34 | Hai lượt tự chọn tiếp, có thể đổi môn hoặc ghé Ink Lab | Mỗi lượt cho một đơn vị. Tổng 25 điểm tập, 22 Drops và 4 tinh thạch trước khi mua sắm. Năng lượng 72 → 60, No còn 63. Đủ lên E2 |
| 11:14 | Tuỳ chọn phơi nắng đủ 12 giây | Năng lượng 60 → 90. Có thể giữ lượt nắng lại cho hôm nay |
| **11:44** | Xem E2 nở | Chi 12 Drops và 4 tinh thạch. Mở bong bóng, C05 và hạng tiếp của các trò đã thắng |

**Thưởng sao.** Số dư trong lịch trên chưa cộng tiền sao. Cộng thêm 3 Drops cho từng phòng hoàn thành đủ ba sao. Đủ cả C01–04 sẽ có thêm 12 Drops ở E2.

**Cách tính.** Lịch giả định 25 giây đầu, ba phòng mỗi phòng 45 giây, sau đó là thời gian thao tác, đọc và xem hoạt cảnh. Kiểm tra [16 cách chọn môn](../Tools/Tests/PetLife.cs). Đồng hồ không khoá tiến hoá. Lượng chơi từ E1 đến E2 tăng từ hai lên bốn lượt thắng. Tốc độ thực tế còn phụ thuộc số lần thử lại và thời gian người chơi ở lại trong phòng.

**Lúc chơi kính.** Hiển thị tiến độ, ba ô sao, gợi ý thao tác, tạm dừng và chơi lại. Khi chạm, bàn tay mẫu nhường chỗ cho dự báo đường bay. Hướng gợi ý dựa vào vị trí hiện tại. Tạm dừng cho phép bật giảm chuyển động. Mỗi phòng chỉ tính khi cả 32 hạt đã thoát. Lưu thưởng một lần, hiện XP thực nhận cùng thanh cấp và chờ người chơi tiếp tục. Khi mở lại từ nền, bỏ cú kéo dang dở và nhận ngay cú mới. Nếu người chơi tự bấm Pause, vẫn giữ Pause. Mỗi lần thoát trừ 7 No, 1 Sạch và 2 Năng lượng. Tổng cả ba phòng là 21 No, 3 Sạch và 6 Năng lượng. Tổng thưởng 24 XP. Quà nền được cấp sau khi hoàn tất chăm ở nhà. Bỏ dở hoặc thử lại phòng chưa xong đều miễn phí. Ở cảnh báo đói, không gửi lực hoặc trừ tài nguyên. Chỉ camera ở cảnh này đến gần, giảm chuyển động tắt thu phóng và lắc.

**Lúc chăm.** Tại Lv3 hãy tiến hoá E1 trước khi quay lại C04. Có thể thắng bài tập tự chọn trước C04 hoặc sau C04. Giao diện dẫn tới điều kiện còn thiếu. Hình dạng tương lai được giấu kín.

**Tiếp tục khi mở lại.** Hồ sơ ghi riêng phòng hiện tại và từng vùng đã tắm. Trước khi chơi bóng xong, không hao nhu cầu theo đồng hồ hoặc tích kiệt sức khi vắng. Khi ứng dụng đóng giữa một phòng kính, tiếp tục từ đầu phòng đó. Hồ sơ v1–v3 đã qua intro giữ nguyên đường chơi riêng. Hồ sơ đã chọn tuổi nhưng chưa xem intro được tiếp tục từ cảnh gặp bé.

Đây là đồng hồ mục tiêu, cần đo lại với người chơi sau khi thêm nút nhấn trong phòng kính và bước ngâm khi tắm. Các mốc tính cả mở game, chọn tuổi và xem xong mỗi hoạt cảnh. [Kiểm thử 64 cặp bài sau E1](../Tools/Tests/PetGlassIntro.cs) · [Hình ảnh và phim từ bản macOS](../Docs/Verification/COghePetLife/FirstContact/review.html)

### Hình thái gốc và phòng pha màu

[Ảnh chụp trực tiếp trên Unity](../Docs/Verification/COghePetLife/InkEvolution/review.html) · [Dữ liệu mực](../Studies/PetLife/Assets/Model/PetInkMix.cs) · [Tiêm lên bề mặt](../Studies/PetLife/Assets/World/HybridInk.cs)

E0 là giọt COghe của bản Google Play, thân thấp đen bóng, hai mắt trắng, hai râu cảm giác. E1–E10 dùng lần lượt mười bậc hình thể cũ. E10 giữ trần chi tiết của E9 cũ. Cả 11 hình thái dùng vật liệu nền của Glass C. Dáng, dấu da, biểu cảm và thói quen tiếp tục phản ánh quá trình chăm. Màu thân do chủ chọn, không tự đổi màu khi tiến hoá.

- Từ Home, chạm biểu tượng bảng màu cạnh quyển sổ. Cũng có thể vào từ Album khi COghe đang thức. Bản thử mở cả 12 ống miễn phí. Chọn rồi giữ trên thân hoặc kéo ống từ khay lên. Chạm khoảng trống không tiêu mực.
- Trong lúc giữ, bán kính lan tăng từ 16 tới 38 mm trong 2,5 giây theo thước đo vật lý của trò chơi. Mỗi hạt giữ tối đa bốn tỷ trọng mực, tổng không vượt 100%. Phần còn lại là chất đen gốc. Khi thả, mực lan dần rồi dừng.
- Khi đủ bốn màu, chọn lọ mới, chọn ô muốn thay và tiêm. Undo phục hồi cả màu bị thay. Reset trả về màu gốc. Done mới ghi vào hồ sơ. Nút quay lại bỏ bản nháp. Việc nhuộm không đổi lực, va chạm, chỉ số hay chi phí.
- Hồ sơ v11 lưu riêng màu hiện tại và màu trên mỗi trang album. Màu đã lưu đi theo lần biến đổi mới. Ảnh chụp hai thế hệ và xem lại không ghi đè trang cũ. Khi nâng cấp v10, giữ gen, số kỳ, ví, lượt chơi và màu đã chọn. Ngoại hình được dựng lại theo thứ tự mới. Người đã ở E9 có thêm đích E10.

### Màn hình và điều hướng

- **Quan sát 360°** tại Home, Care, bếp, tắm, ngủ, sân nắng và đồ chơi. Kéo thanh 360°, chạm hai bên để quay từng 45° hoặc giữa để trở về phía trước. Khi có nút trở lại bài tập, thanh thu gọn còn kéo và chạm về trước. Tận dụng nền trống ở những phòng cho phép. Dụng cụ và điều khiển phơi nắng có vùng chạm riêng. Mở rộng bệ phòng để dành chỗ cho thiết bị, vẫn giữ khung chính diện khi luyện tập.

- **Home** theo [mẫu phòng lab sáng](../Docs/ArtDirection/COghe/PetLife/MobileUI/lab.png). Chạm huy hiệu góc trái để xem chỉ số. Vòng quanh huy hiệu thể hiện XP lên cấp, bên cạnh là Lv, Day và bậc E. Sách mở album, bánh răng mở cài đặt, trái tim mở trò đoán ý. COghe ở giữa, có khoảng trống cho những hình thái rộng. Khay dưới chân bé đưa thẳng đến **Feed · Wash · Rest · Play**, mỗi cung màu biểu thị một nhu cầu. Ba nút **Train**, **Campaign** và **Evolve** nằm dưới khay. Ở E10, **My form** mở hình thái cuối và ảnh so sánh.
- **Ở nhà**, bé bò vài nhịp rồi dừng lại khám phá. Có lúc đuổi đốm sáng, hắt hơi, nghiêng đầu nghe, ngáp, nhún nhảy, ra hiệu điều mình cần, tự chải chuốt hoặc cúi chào. Vuốt trúng chỗ bé đang đứng để âu yếm. Bé dừng lại trong lúc chủ chạm. Khi kiệt sức hoặc bật giảm chuyển động, bé ở yên trên bệ. Đi lại tự phát không làm thay đổi tâm trạng, điểm hay tài nguyên.
- **Chăm sóc** dùng thao tác với đồ vật của phương án B. Đưa đồ ăn đến gần miệng, di xà phòng, kéo vòi, lau khăn, chạm giường để ngủ hoặc đưa món đồ chơi đã sở hữu ra sàn. Bỏ tay ngoài vùng ăn sẽ trả món về khay. Mua đồ cần xác nhận riêng. **Rest** cho chọn ngủ hay phơi nắng và báo thời lượng, lượt nắng còn lại. **Care** trong huy hiệu hiển thị cả bốn số đo và tiến độ nhận XP. Lúc kiệt sức, khay đưa về các bước phục hồi.
- **Campaign** ở giữa khay Home, hiển thị XP thực nhận và điều kiện của 40 phòng. **Train** mở thẳng danh sách **Mini games**. Linh hoạt có 5 trò mới cùng Candy Vault. Ba môn khác giữ 21 bài trong ba nhóm và ba trò ngắn. Xem bài miễn phí.
- **Evolve** dùng cùng một quả trứng bí ẩn cho mọi dòng. Thẻ chính chỉ dẫn một việc tiếp theo, luôn ghi chi phí tiến hoá. **Details** mở toàn bộ điều kiện, gồm cả ngày nuôi từ E3. Khi chỉ thiếu ngày, **Go to bed** mở phòng ngủ. Đủ điều kiện mới cho giữ nút xác nhận tiến hoá. Album chỉ chứa hình thái đã có.
- Mỗi phòng 3D dùng góc chính diện hơi nhìn xuống mặt bàn, hậu cảnh có chuyển động nhỏ. Vuốt nền trống mới xoay nhẹ phòng. Cử chỉ chạm vào đồ vật theo đồ vật đến lúc thả. Bài Slime giữ góc chính diện, camera di chuyển theo bé. Lệnh UI không xuyên xuống thế giới. Portrait điện thoại và tablet, vùng chạm ≥48 px logic, biểu tượng đi cùng phản ứng, tiếng Anh mặc định.
- **Bận** trong 30–60 giây vẫn chăm được một nhu cầu. **Rảnh** trong 3–6 phút đủ chơi hai lượt. Khi các thanh đều tốt, COghe có thể chủ động làm trò hoặc nằm cạnh người chơi, không dựng thêm việc vặt để lấp thời gian.

## 2. Chăm sóc

### Bốn thanh và một lịch sử chung

Các thanh nằm trong 0–100. Lưu số lẻ, chỉ làm tròn khi hiển thị. Hồ sơ mới được miễn hao tự nhiên trong 15 phút tính từ lúc vào phòng kính đầu tiên. Hồ sơ chơi tự do trước đây giữ mốc 10 phút. Nếu hướng dẫn bắt buộc kéo dài hơn, bé tiếp tục được miễn hao cho đến khi chơi bóng xong. Ngoài khoảng này, các thanh vẫn hao khi đóng game. Trừ theo thời gian thực một lần khi mở, về Home hoặc đến mốc hẹn. Một lần tập đã bắt đầu được phép hoàn tất. Nếu một điều kiện không đạt vì số lẻ, UI phải hiện thiếu ít nhất 1 điểm.

| Thanh | Hao mỗi giờ | Mỗi lượt tập tính phí | Hệ quả khi thấp | Đường phục hồi luôn có |
|---|---:|---:|---|---|
| No | 3 | −4 | Dưới 25 không vào tập, bụng reo, hai râu chỉ vào bếp | Táo miễn phí +35 |
| Sạch | 1,5 | −3 | Dưới 35 lấm bụi và hắt hơi ở nhà. Vẫn tập được | Ngâm rồi xoa, xả và lau lên 100 |
| Năng lượng | 1 | −6 | Dưới 6 không vào tập, gục dần, thở phồng xẹp | Nắng một lần mỗi ngày của bé, tối đa +30, trần 100. Ngủ đủ hồi lên 100 |
| Vui | 2 | 0 | Dưới 40 ít chủ động, dưới 20 cần trấn an nếu muốn phối hợp tốt | Vuốt an ủi +20, một trò hoàn chỉnh +40 |

Đủ tập khi Lv và bài đã mở, thức, hết kiệt sức, No ≥25 và Năng lượng ≥6. Đủ sức tiến hoá khi thức, ở nhà, hết kiệt sức và **cả bốn thanh ≥60**. Sạch và Vui có vai trò rõ trong việc lớn lên nhưng không buộc người chơi làm đủ bốn việc trước mỗi lượt.

### Ký ức chăm sóc từ E1 đến E10

**Bốn thanh lúc bấm tiến hoá quyết định bé có đủ sức.** Cách bé sống trong cả kỳ quyết định dấu ấn mang sang hình thái kế tiếp. Ví dụ, hai Kraken cùng được cho ăn đến no trước lúc nở vẫn có thể khác nhau vì một bé thường xuyên ngủ đủ, bé kia được chơi nhiều hơn.

Mỗi thanh tích luỹ diện tích dưới đường mức theo giây từ lần nở trước. Tính cả thời gian đóng game, đoạn được miễn hao, thời điểm ngủ đủ và đoạn đã cạn. Chia cho tổng thời gian rồi làm tròn từng mức về 0–100. Các bước bắt buộc 1–7 của buổi đầu không tính. Trong 60 giây tự do đầu tiên trước E1, độ chênh từng thanh so với trung bình tăng dần từ 0 đến 100% để việc vừa được dạy tắm không tự chốt kết quả. Kỳ chưa có thời gian quan sát dùng bốn giá trị 50.

Khi thanh cao nhất hơn thanh thứ hai ít nhất 6 điểm, bé mang đặc điểm của thanh đó. Nếu gần bằng nhau, bé mọc mào ngọc. Người chơi chỉ thấy kết quả và lời nhắc về cách chăm sau khi vỏ trứng vỡ.

| Dấu ấn | Hình dáng và dấu da | Tính cách thể hiện ở Home |
|---|---|---|
| No | Má đầy, sừng cuộn, vằn ánh bạc | Hít hà rồi phồng má và nuốt ực |
| Sạch | Mang rủ như giọt nước, vảy hình thoi | Ngắm sườn, rũ giọt nước, ngẩng đầu |
| Năng lượng | Vây vút cao, dấu chớp | Thu mình lấy đà rồi bật nhún hai nhịp |
| Vui | Râu đầu tròn lớn dần thành trái tim, đốm sáng | Đưa má mời vuốt, thả tim |
| Cân bằng | Mào có đốm sao, xoè thành năm nhánh ở E10 | Cúi chào rồi chậm rãi xoè mào |

Độ biểu hiện của từng nét dùng 45% tỉ trọng luyện tập, 30% trung bình thanh liên quan, 20% đặc điểm bẩm sinh và 5% biến thiên cố định theo cá thể và kỳ. Ghép No với Sức mạnh, Sạch với Sáng tạo, Năng lượng với Sức bền, Vui với Linh hoạt. Công thức này điều chỉnh độ phát triển và cử chỉ. Quy tắc chọn dòng, môn bổ trợ và tỉ lệ đột biến E5/E8 vẫn giữ nguyên. Nền đen bóng được giữ xuyên suốt. Nhuộm màu giữ nguyên hoa văn và hình thể.

Tính cách biểu hiện khi chào, đáp lại vuốt chạm và bò ở Home. Dáng bò còn giữ 36% ảnh hưởng từ số đo kỳ trước nếu đã có. Bé mệt, buồn, đang hồi sức hoặc đang ngủ được ưu tiên nghỉ. Tắt lời chào khi giảm chuyển động hoặc người chơi đang xoay phòng. Kết quả chỉ đổi sau một lần tiến hoá thành công. Từ v8, hồ sơ lưu tổng thời gian và bốn tổng tích luỹ, mỗi trang mới lưu thêm bốn số trung bình. Album đã có dùng đúng công thức cũ. [Xem ảnh và video kiểm chứng](../Docs/Verification/COghePetLife/CareEvolution/review.html).

### Điểm trưởng thành

Mỗi thanh có một bộ đếm riêng cộng lượng phục hồi thật sau khi chặn ở trần. Mỗi 30 điểm hồi cho +2 XP. Giữ phần lẻ từ 0 đến dưới 30. Tối đa hai lần thưởng XP cho mỗi thanh trong 24 giờ trượt theo thời gian thực. Sang ngày mới của bé giữ nguyên các suất đã dùng và điểm lẻ. Nếu đã hết lượt, bỏ phần nguyên vượt, vẫn nhận chăm và phản ứng đầy đủ. Ngủ và phơi nắng cùng tính vào Năng lượng. Lặp thao tác khi đã đầy, bấm nhầm, mở cửa hàng, hoàn thành quảng cáo hay thắng một bài tự nó không tạo XP chăm sóc.

Ví dụ, ăn táo khi No 45 cho +35 thật, thưởng 2 XP và còn 5 điểm lẻ. Bánh dâu +75 khi No 80 chỉ tính +20. Người thường chăm sớm vẫn được cộng dồn. Mỗi mốc XP có phản hồi nhỏ, không che nhân vật. Lv1 = 0 XP, Lv2 = 10, từ Lv3 cần tổng `30 + 40 × (Lv − 3)`. Lên Lv không tiêu XP, lột xác không đặt lại Lv.

**Thưởng luyện tập từ E2.** Mỗi lượt thắng luyện tập đã nhận thưởng cộng 2 XP trưởng thành nếu còn một trong bốn suất. Từng suất mở lại sau đúng 24 giờ tính từ lúc nhận, kể cả offline. Các suất giữ nguyên khi sang ngày của bé, khi tiến hoá hoặc qua nửa đêm. Trước E2, ở chế độ tập thử miễn phí, khi thua, bỏ lượt hay nhấn Retry đều không cộng XP tập. Nếu thử lại và thắng thì nhận đúng một phần thưởng cho mã lượt. Chơi lại bài gốc trong lượt đã trả phí vẫn hưởng cùng quy tắc. Hết bốn suất vẫn nhận toàn bộ phần thưởng còn lại. Ở E10 còn XP, điểm môn và Drops. Cùng một cấp mở đồ chơi và bài mới dù lần cộng cuối đến từ tập hay chăm.

Training bay hiện số suất, sau đó đếm tới suất gần nhất. Bảng thắng chỉ ghi XP thực nhận. XP, ví, sao, thời điểm cấp và trạng thái lượt ghi trong cùng giao dịch. Hồ sơ v6 thêm bốn mốc thưởng, thời điểm dùng nắng đầu tiên và lượng thực hồi. Hồ sơ v1–v5 nhận hạn mức mới đầy đủ. Giữ kỳ, điểm và hình thái cũ, không truy lĩnh thưởng của các trận trước.

### Bếp · ăn có khẩu vị

Bàn bếp bằng sứ ấm, tủ kính, cây nhỏ và một đĩa thức ăn. Kéo thức ăn tới gần, mắt nhìn, miệng vươn ra, nuốt rồi diễn. Thả ngoài tầm trả về đĩa. Khi No đạt 90 trở lên, bé nhận thêm tối đa ba món. Bé nhai, phồng bụng, lim dim mắt rồi nấc nhẹ. Bụng tròn hơn sau mỗi món. Từ lần thứ tư bé lắc đầu, ví giữ nguyên. Khi No xuống dưới 90, bữa bình thường tiếp theo mở lại ba lượt ăn thêm.

Trong ba lượt này, nhãn **Treat** thay điểm No. Giá món vẫn hiện rõ, táo vẫn miễn phí. Mỗi món ăn thêm chỉ tính tiền một lần khi bé nhận. Điểm No, XP và lịch sử nuôi giữ nguyên. Hồ sơ v13 lưu số lần đã ăn thêm, kể cả khi thoát game. Hồ sơ cũ bắt đầu với đủ ba lượt.

Mỗi lần một thanh chăm sóc tăng, hiện biểu tượng, tên chỉ số và mức tăng thực ngay phía trên đầu bé. Ví dụ, từ No 88 lên 100 thì hiện **Food +12**. Bé mỉm cười, má hồng và khép miệng sau khi nhai. Khi tắm, bắt nắng, ngủ đủ, chơi đồ chơi hoặc vuốt ve, phản hồi đi theo đúng thanh được tăng. Chế độ giảm chuyển động giữ nhãn ở vị trí cố định.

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

Mỗi bước có thanh tiến độ riêng. Nhấc tay khi đang tắm vẫn giữ phần đã làm trong phòng. Khi rời phòng hoặc mở lại game, hồ sơ lưu các vùng đã xoa, xả hoặc lau. Nếu chưa xoa được vùng nào, cần ngâm lại. Hồ sơ đang tắm dở tiếp tục đúng bước. Chỉ sau khi lau khô mới tăng Sạch lên 100. Điểm trưởng thành phụ thuộc lượng sạch phục hồi và số suất XP còn trong 24 giờ qua. [Xem bản chạy trong Unity](../Docs/Verification/COghePetLife/OrbitTraining/review.html).

### Phòng ngủ và sân nắng · cùng một thanh, hai cách sống

**Bé cần tắm.** Khi Sạch dưới 30, da nổi vết ố và nấm. Bé ngứa, lắc mình rồi liếm má khi rảnh ở Home, bếp hoặc phòng nghỉ. Động tác liếm không hồi điểm. Xả bọt làm mờ vết bẩn, lau xong cũng loại luôn ký sinh trùng. Trong phòng kính chỉ giữ vết ố để đọc được dáng nhảy.

**Orbit Ball.** Chạm để tung thấp hoặc vuốt lên để tung cao. Bóng và COghe cùng rơi với gia tốc 9,81 m/s². Bé lấy đà rồi trả bóng bằng đỉnh đầu đang biến dạng. Ba lần trả bóng hoàn tất một lượt. E1 giữ mắt trắng, má tròn, da mực bóng của E0 và nhú đôi vây nhỏ. Nút tiến hoá ánh vàng khi đủ điều kiện, giữ sáng tĩnh nếu giảm chuyển động.

**Ngày bên COghe.** Hồ sơ mới bắt đầu ở **Day 1**. Mỗi giấc trọn vẹn cộng đúng một ngày, kể cả giấc hồi sức. Đi ngủ tối thứ Sáu rồi mở lại vào thứ Hai cũng chỉ tiến một ngày. Có thể hoàn thành nhiều giấc trong một ngày thực nếu có lý do cho bé ngủ. Mở lại ứng dụng, qua nửa đêm và lột xác đều giữ nguyên Day. Hao nhu cầu, giới hạn XP và mốc vắng chủ 72 giờ vẫn tính theo thời gian thực.

**Ngủ thường.** Sau hướng dẫn, khi bé đang thức, khoẻ và ở ngoài lượt tập, người chơi có thể cho bé ngủ nếu Năng lượng dưới 100, đã dùng lượt nắng hoặc còn thiếu ngày cho lần tiến hoá kế tiếp. Nếu bé đã đầy năng lượng, còn nắng và đủ ngày, phòng chăm sóc hiện **Fully rested**. Trong phòng ngủ, chạm một lần lên giường hoặc nút **Sleep** để bắt đầu. Người chơi vẫn có thể kéo chăn cho bé trước khi ngủ. Thời lượng tính theo **Lv lúc bắt đầu ngủ**, lưu cả giờ bắt đầu và giờ kết thúc. Công thức `SleepTimeAt(Lv) = min(3600, 30 + 60 × (Lv − 1))` giây.

| Lv | 1 | 2 | 3 | 6 | 25 | 60 | Từ 61 |
|---|---:|---:|---:|---:|---:|---:|---:|
| Giấc thường | 30 giây | 1 phút 30 giây | 2 phút 30 giây | 5 phút 30 giây | 24 phút 30 giây | 59 phút 30 giây | 60 phút |

**Khi thức dậy.** Giấc ngủ tiếp tục khi tắt màn hình hoặc đóng game. Đến hạn, Năng lượng lên 100, Day tăng một và đèn nắng sẵn sàng lại. Sau đó mới tính hao tự nhiên cho thời gian còn lại. **Wake early** mở xác nhận **Keep sleeping** hoặc **Wake up**. Dậy sớm chỉ kết thúc giấc, giữ nguyên ngày và lượt nắng, mất phần hồi của giấc dở. Bé chỉ chơi đồ chơi và tập khi thức.

**Bỏ qua giấc thường trong bản thử.** Nút **Watch ad · Skip sleep** có nhãn **Test only · No real ad**. Chạm để mô phỏng nhận thưởng, hoàn tất đúng giấc đang ngủ theo mã giấc, kể cả khi mới bắt đầu. Game không tải quảng cáo hay gọi SDK. Chỉ hoàn tất một lần, đồng hồ thực và thời gian chờ XP vẫn chạy bình thường. Suốt quá trình hồi sức, game ẩn nút này và khoá đánh thức sớm.

**Nắng.** Mỗi ngày của bé có **một lượt**. Kéo COghe theo vùng sáng, giữ trong vùng đủ 12 giây tích luỹ. Nhấc tay hoặc rời vùng sáng thì tạm dừng. Khi Năng lượng đã đầy, game giữ lượt cho lần sau. Hoàn thành hồi tối đa 30 điểm, trần 100. Ví dụ, từ 80 lên 100 chỉ cộng 20 điểm thật và dùng hết lượt. Ngủ trọn mới cấp lượt mới và xoá tiến độ phơi dở. Chạm Năng lượng khi đã dùng nắng để đến **Sleep pod**. Chờ qua 24 giờ, tiến hoá hoặc mở lại game đều giữ nguyên trạng thái đèn.

**Màu da.** Ánh nắng làm viền da ấm ngay. Màu lâu dài phụ thuộc tỷ lệ năng lượng hồi thật từ nắng so với giấc ngủ trong kỳ. Khi đang hồi sức, phần năng lượng phục hồi không cộng vào hai tổng sắc tố này. Thích ngủ thì thiên lạnh, thích chạy theo nắng thì thiên ấm. Lớp nhuộm của người chơi luôn tách khỏi màu gốc. Thay đổi màu hiện tại không tiết lộ kết quả tiến hoá.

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
3. **Phiên 2.** Khi trở lại hoặc tiếp tục trong cùng app sau mốc giờ, tắm xong và chơi một lượt. Sau cả hai việc, thanh nào còn dưới 60 thì bù ngay bằng chăm miễn phí. Chẳng hạn Vui có thể còn 58 sau khi chơi, vuốt thêm một lần là đủ. Nếu về muộn, dùng táo và phơi nắng khi cần. Bé đón lại đồ chơi quen, mở tập. Nếu năng lượng xuống dưới 60 khi chờ ở phiên 2, bé có thể ngủ thêm một giấc tính theo Lv, vẫn khoá bỏ qua. Giấc bắt buộc giữa hai phiên luôn tròn một giờ. Giữ cờ đã tắm và đã chơi. Không bắt đầu lại phiên 1 vì về muộn. Tiến trình hai phiên lưu qua đóng/mở ứng dụng.

Không gieo cảm giác tội lỗi. Lời mời “A little care?” kèm hành động cụ thể. Ngày bận chỉ cần một cử chỉ chăm thực sự là có ý nghĩa.

### Sau buổi đầu

Từ E2 đến E8, khi cần luyện tập, lời mời ở Home ghi đích và số lượt thắng trong kỳ. Ưu tiên phục hồi và nhu cầu dưới 60. Nếu còn thiếu lượt thắng hoặc tổng điểm, người chơi được tự chọn môn. Khi đã đủ hai mục này, chạm lời mời sẽ đưa thẳng tới môn dưới sàn có điểm thấp nhất. Các dòng chỉ số trên màn tiến hoá cũng dẫn tới đúng môn. Mở danh sách bài chưa trừ năng lượng.

Nếu chỉ thiếu ngày, Home hiện bong bóng mặt trăng và dẫn đến phòng ngủ, kể cả khi Năng lượng đã đầy. Nếu chỉ còn thiếu cấp chăm, Home đề xuất một hành động có thể cộng XP. Bảng Care hiển thị phần còn thiếu đến lần thưởng tiếp theo theo lượng thực hồi. Mỗi nhu cầu có hai lượt 2 XP trong 24 giờ liên tục, mỗi lượt cần 30 điểm hồi. Khi đã hết lượt, hiển thị số giờ hoặc phút còn đợi. Khi ngủ xong lúc app ở nền hoặc đang hỏi đánh thức, cập nhật đúng trạng thái tỉnh hoặc phiên hồi sức thứ hai.

## 3. Campaign và luyện tập

### Nguồn XP chính

- **C01–C30** nhận tổng 9.267 XP khi thắng lần đầu, tăng từ 3 lên 1.269 theo [bảng thưởng](../Docs/LevelDesign/COghe/PetFoundry/BALANCE.md). [C31–C40](../Docs/LevelDesign/COghe/PetMagnet/README.md) cộng thêm 29.793 XP, tổng 39.060 XP cho 40 phòng. Đủ ba sao nhận thêm 3 Drops. Giữ nguyên điểm môn và tinh thạch.
- Thắng lại nhận ⅓ XP ngay cả khi lặp cùng phòng. Mục tiêu ôn dịch 7 vị trí trong các chương đã qua và chỉ đóng vai trò gợi ý. Miễn phí khi nhặt booster từ C03. Chơi được C21–25 từ E4 và 120 điểm luyện, C26–35 từ E5 và 230 điểm luyện, C36–40 từ E6 và 390 điểm luyện, lần lượt sau phòng liền trước.
- **C04–C40** chỉ tăng lực khi ngón tay kéo vượt vạch cũ. Từ 2 tới 26 điểm Linh hoạt, phần thưởng tăng từ 0 tới 5% tốc độ khi kéo tối đa. Các cú 0–100% và ba phòng mở đầu giữ đường bay cũ. C11–C20 đã áp dụng Sức mạnh và Sức bền. Biến hình chuyên biệt nằm trong [kế hoạch C21–C30](pet-life/CAMPAIGN_EXPANSION.md).

**Mỗi trò cần tới thân mềm.** Nếu thay COghe bằng một viên bi mà vẫn chơi giống hệt, phải tìm lại vai trò của bé. Thời lượng mục tiêu 25–60 giây cho bài cơ bản, 60–90 giây cho bài phối hợp. Dạy một động tác, cho lặp ở hoàn cảnh khác, sau đó mới ghép. Không cần thắng mọi bài khó để được tiến hoá.

### Mini games · 9 trò với 36 thử thách

Chạm thẻ để chọn trò. Vuốt dọc xem thêm, có vạch báo vị trí bên phải. Chỉ mở bài khi chạm và nhả trên cùng một thẻ. Khi đã vuốt, dù quay tay lại thẻ cũ hoặc thả trên nút Care thì vẫn ở nguyên danh sách. Trở về từ nhóm bài giữ vị trí cuộn. Thẻ khóa ghi mốc mở tiếp theo.

Bốn môn xuất hiện từ E1. Chơi 4 hạng độc lập của mỗi trò. [Năm trò Linh hoạt mới](../Studies/PetLife/Assets/Training/Agility.md) dạy người chơi nén và thả trong Achoo!, phóng lưỡi trong Snack Snap, vuốt theo nhịp trong Tentacle Beat, đỡ bóng trong Jelly Juggle và tạo dáng trong Freeze Flash. Hai trò đầu mở E1. Ba trò sau mở E2, E3 và E4. Mỗi trò tăng từ 3 lên 5, 7 rồi 9 pha thành công.

Bốn trò đã có giữ đường tiến độ và kỷ lục riêng. [Kiểm tra vật lý và nhịp tăng khó](../Docs/Verification/COghePetLife/MiniPhysics/README.md) · [Xem chuyển động](../Docs/Verification/COghePetLife/MiniPhysics/review.html)

| Trò và môn | E1 · học động tác | E2 · gặp cơ quan | E3 · đọc tình huống | E4 · phối hợp |
|---|---|---|---|---|
| [Smash Lab](../Docs/LevelDesign/COghe/PetSmashLab/README.md) · Sức mạnh | Kéo xuống nén mình, thả phá 3 cột băng | Chọn cột bắt đầu phản ứng dây chuyền, 5 cột | Dùng một vạch để bật lò xo, kết hợp tia di động, 6 cột | Phối hợp cú nhẹ, cú mạnh và phá giáp, 9 cột |
| [Candy Vault](../Docs/LevelDesign/COghe/PetCandyVault/README.md) · Linh hoạt | Kéo ngược rồi thả, lấy 2 kẹo | Nảy trên trống có tia chớp để mở khoá, 4 kẹo | Vừa mở khoá vừa đón đầu 6 kẹo di chuyển | 8 kẹo, có viên cần kích hoạt cả hai trống |
| [Living Bridge](../Docs/LevelDesign/COghe/PetLivingBridge/README.md) · Sáng tạo | Nối sao, tạo 2 cầu để kẹo lăn về | Đổi hướng quanh gai ở 3 bàn | Qua một chốt điện trước khi lên cao, 4 bàn | Nối hai chốt điện theo thứ tự và tránh gai, 5 bàn |
| [Bubble Dive](../Docs/LevelDesign/COghe/PetBubbleDive/README.md) · Sức bền | Lướt ngang đón 4 bóng | Giữ để thu hẹp thân qua cổng, 7 bóng | Bám theo dòng đổi hướng, 11 bóng | Thả cho thân phồng ở vòng tím, giữ để ép qua khe vàng, 16 bóng |

**Nguyên tắc mở rộng.** Mỗi thử thách sau yêu cầu thêm một quyết định bằng cử chỉ bé đã học. Người chơi nhìn thấy nguyên nhân thành công trên cơ thể bé và môi trường. Khi hụt, cho chỉnh ngay chỗ vừa sai, chẳng hạn tháo nút nối cuối hoặc đón lại bóng vừa trôi. Các biến thể chơi lại đổi hướng, bố trí hoặc nhịp theo số lần hoàn thành. Hình dạng sau tiến hoá không thay đổi giới hạn va chạm.

**Nhịp buổi đầu.** Sau E1 còn 84 năng lượng. Thắng C04 và ba bài tự chọn còn 60. Điểm tập chỉ đến từ bài tự chọn. Người chơi có thể đổi thứ tự.

**Chơi tiếp.** Sau mỗi phòng, ưu tiên phòng kế đã mở. Nếu cần bù thức ăn hoặc năng lượng, nhớ phòng được chọn để tiếp tục sau khi chăm. Nếu thiếu điểm tập, mở danh sách trò. Nếu thiếu hình thái, chỉ tới điều kiện cần hoặc tiến hoá. Sau bài luyện tập, ưu tiên hạng kế, bài khác cùng môn, sau cùng mới chơi lại. Vé chỉ trừ ở thao tác chơi thật. Người chơi có thể đổi môn ở Mini games và vào Ink Lab trên các bảng thắng đầu E1. Sau khi chăm, ưu tiên trở lại bài đang chờ, rồi nhu cầu thấp, tiếp đến mục tiêu đang mở.

**Ghi tiến độ.** Hồ sơ v10 tách thêm 20 kỷ lục mới, giữ 16 kỷ lục cũ. Lượt đang chơi được tiếp tục với cùng bố trí và năng lượng đã trả. Lượt tập chờ thưởng mở ở bước nhận điểm phụ. Lượt Campaign mới chốt trực tiếp XP. [Xem thử và kiểm tra](../Docs/Verification/COghePetLife/Campaign/README.md).

### Hướng thiết kế mở rộng sau E4

Chọn bài kế tiếp theo điều người chơi muốn thử với cơ thể của bé. Mỗi môn giữ một cử chỉ chính để có thể chuyển trò mà không phải học thêm nút. Bản 21/12 đã có độ dốc cầu, lò xo và vòng phồng trong bốn hạng đầu. Các biến thể dưới đây là đề xuất cho hạng tiếp theo.

| Môn | Khoảnh khắc mới | Bài dạy | Bài phối hợp |
|---|---|---|---|
| Sức mạnh | Bé nén nhẹ để hạ từ từ, nén mạnh để phá | Hạ một cột đến đúng vạch bằng cú nhẹ. Vạch sáng báo lực trước khi thả | Hạ hai cột thành bậc cùng độ cao rồi phá giáp cột giữa. Nếu quá tay, cột tự nạp lại một ô |
| Linh hoạt | Bé lưu lực khi chạm đệm | Đáp lên đệm giữ. Chạm thả lần hai lúc kẹo đi ngang | Chọn đường qua trống hoặc đệm giữ. Hụt thì về đệm cuối, không mất số kẹo đã ăn |
| Sáng tạo | Đường cong của tua điều khiển tốc độ kẹo | Chuyển một móc để kẹo lăn chậm vừa đủ qua cổng | Nối sao, tránh gai, rồi uốn khúc cuối. Cho kẹo trở lại đỉnh và giữ nguyên đường đã nối khi hụt |
| Sức bền | Thân mỏng để lách, thân rộng để gom khí | Thả tay trong khoang rộng để thu một chùm bóng | Đổi nhịp giữ và thả giữa đoạn nước xiết và vùng lặng. Cho hồi hơi tại khoang gần nhất |

Khi thử với người chơi mới, quan sát lần đầu họ **chủ động đổi cách làm**. Ví dụ trong Smash Lab, họ có chọn ô nổ trước thay vì cứ đập lần lượt từ trái sang phải không? Nếu người chơi chỉ lặp thao tác đầu tiên là qua, sửa bố trí và đường giải. Nếu họ đã hiểu nhưng chạm hụt, sửa vùng chạm, nhịp chuyển động hoặc gợi ý. Theo dõi riêng lý do dừng vì hết năng lượng để tránh đánh đồng với độ khó.

### Mini games · Ba nhóm với 21 bài luyện tập

Các thẻ **Power gym**, **Puzzle lab**, **Race track** lần lượt mở 7 bài Sức mạnh, 7 bài Sáng tạo và 7 bài Sức bền ngay trong cùng danh sách. Các gia đình E0 cũ thấy ba thẻ này trước những trò mở từ E1. Các phòng kính có lối vào riêng từ Home.

[Mục tiêu và đường giải của từng bài](../Studies/PetLife/Assets/Training/README.md) · [Hình và video trước khi tách Campaign](../Docs/Verification/COghePetLife/OrbitTraining/review.html)

| Môn | Học động tác | Kỹ năng kế tiếp | Phối hợp cuối tuyến | Thao tác hạng 1 |
|---|---|---|---|---|
| Sức mạnh | Đẩy lõi theo hướng mũi tên | Đổi phía, nâng tạ, kéo ròng rọc, đẩy trên dốc | Đổi hướng và hãm vừa lực ở mọi trạm | 3 → 4 → 5 → 6 → 7 → 8 → 9 |
| Campaign | Kéo ngược rồi thả để đáp lên nút mở cửa | Luồn khe, nảy qua đệm, leo giếng, mượn gió để tới các nút trên cao | Đổi vách giữa hai tháp, đẩy thùng, phối hợp khe, đệm và gió | Mỗi cú bật là một quyết định về hướng và lực |
| Sáng tạo | Ghép vật với bóng | Điền hình, tìm cặp, nhớ mã, xoay nhánh ống | Chuỗi đố kết thúc bằng hai sao sáng đồng thời | 3 → 4 → 6 → 7 → 9 → 12 → 17 |
| Sức bền | Chạm đúng phách | Đổi chân, biến nhịp, nhảy, cúi | Vượt dốc và rào liên tiếp | 4 → 5 → 6 → 7 → 8 → 9 → 10 |

So đường giải tham khảo ở cùng hạng. Mỗi bài trong ba nhóm tăng qua 5 hạng. Ở hạng 5, bài cuối Power gym cần 13 thao tác, Puzzle lab 33 và Race track 14. Sau đó đổi bố trí ở hạng Mix. Trong Campaign, mỗi cú kéo thả tạo lực tính một lượt. Ở Train, mỗi trò quy định động tác riêng. Một cú bật có thể nảy nhiều lần, nhấn nút rồi trượt qua cửa. Độ khó còn phụ thuộc diện tích điểm đáp, hướng tiếp cận và cách phối hợp cơ quan. Khi mở một bài mới, yêu cầu đủ cấp và qua các bài trước cùng môn. Bảo toàn lượt đang chơi và quyền vào bài đã thắng của hồ sơ cũ.

### Campaign · Một cách điều khiển cho mọi phòng kính

Bản thử dùng mười phòng kéo thả từ hồ sơ [Slime trên main tại 8223e30e](https://github.com/aurora-teamplayer01/GravityBox/tree/8223e30e9354100915e439121fa9e1d95ab98720/Docs/LevelDesign/COghe/SlimeTrial). Mốc mở theo [điều kiện Campaign](../Studies/PetLife/Assets/Model/PetLifeModel.cs).

**Quy tắc cho C01–C10 và mọi phòng về sau.** Khi COghe đang bám, đặt một ngón trong vùng chơi, kéo ngược hướng muốn bật rồi thả. Hướng và độ dài cú kéo quyết định vận tốc ban đầu. Camera đứng yên lúc ngắm và theo bé sau khi thả. Chế độ giảm chuyển động bỏ phần đón trước quỹ đạo. Bé bay liên tục cho tới lần bám tiếp theo. Trọng lực, gió và va chạm tự quyết định phần còn lại.

Chỉ thay đổi bố trí và cơ quan. COghe làm nút lún khi đáp, đẩy thùng bằng va chạm và kích hoạt cảm biến bằng thân. Không yêu cầu chạm trực tiếp vào cơ quan, kéo ngang để chọn điểm đáp, điều khiển giữa không trung, bấm theo hiệu lệnh hay dùng nút kỹ năng. Các cách chơi khác thuộc **Train**.

**C01–C07.** S1 → **S5 nhiều khe ở vị trí hai** → S6 → S13 → S4 → S11 → S18.

S1 dạy người chơi dùng thân bé nhấn nút vàng trên sàn. Nút lún và chuyển xanh ngọc, cửa trượt mở. S5 giữ ba khe hẹp nguyên bản. Từ S6, nút sáng kế tiếp dẫn bé từ vách lên trần rồi xuống bệ. Hụt thì tìm đường quay lại, các nút đã nhấn vẫn sáng. S13 đòi hỏi đổi hướng giữa các bậc có mặt dưới trơn. S4 cho leo giếng bằng cách bật chéo từ vách này sang vách kia. Hai phòng sau kết hợp bậc, nút và gió ngang hoặc gió nâng. Độ khó đến từ cách đặt cơ quan trong không gian.

**C08–C10.** C08 **Twin Spires** (S16) đặt bệ so le hai bên cột nảy. C09 **Cargo Climb** (S17) kết hợp luồn khe, leo bậc và dùng lực bật đẩy thùng. C10 **Reactor Run** (S20) nối vách công tắc với khu hàng, đệm nảy và luồng nâng. Giữ nguyên vị trí trên bản đồ, điều kiện vào và XP của ba phòng.

**Ký sinh trùng.** C05–08 và C11–15 có sinh vật bò qua các đoạn kính. Một, hai hoặc ba con bám làm giảm lần lượt 20%, 32% hoặc 42% vận tốc phóng so với lúc sạch. Đây là tổng mức giảm. Không thay đổi trọng lực hay lực kéo của người chơi. Đường ngắm tính cùng vận tốc này. Tắm đủ ba bước hoặc chạm viên thuốc trong phòng để gỡ tất cả. Khi còn ký sinh, vào phòng mới hoặc thử lại đều có thuốc trong tầm cú bật đầu. Ở C01, đợi COghe chạm sàn mới đặt thuốc. [Số đo lực và độ cao](../Docs/Verification/COghePetLife/Clearance/README.md). C09–10 tập trung vào đẩy thùng. C12, C14, C16 và C18 có cửa bên trái.

**C11–C15.** Người chơi vẫn kéo ngược rồi thả. Chạm dải hổ phách để bám 2,8–4,2 giây tuỳ Sức mạnh. Dải báo thời gian trước khi tuột. C13 dạy đối trọng, C14 có tay đòn chở bé vượt trụ ở chốt 10 và C15 quay lại cùng toa sau khi đảo ray. Các chốt sáng lần lượt khi thân bé đáp đúng mặt.

**C16–C20.** Thời gian lặn 5–7 giây tuỳ Sức bền. Van, túi khí, phao, thùng trượt và toa dẫn đến cửa mái. Khi cạn hơi, bé ngáp, nhắm mắt rồi nổi lên mặt nước. Cá sọc tuần tra trong đường chấm đỏ. Mỗi đàn mất 2,10 / 1,94 / 1,77 / 1,61 / 1,44 giây tương ứng C16–C20 để áp sát trước khi cắn. Ra khỏi vùng sẽ cắt cơn đuổi. Cả hai tình huống thua đều kết thúc lượt trong phòng, giữ cá thể. Chỉ bấm Retry mới về đầu phòng, không bị trừ phí thêm. Hồ sơ v12 lưu trạm thở để khôi phục cả vị trí cơ quan khi mở lại. Bản thử và các điều chỉnh so với kế hoạch được ghi trong [10 hồ sơ phòng](../Docs/LevelDesign/COghe/PetFlood).

Ba phòng đầu chạy theo câu chuyện. C04 mở ở E1. C05, C06–07 và C08–15 cần E2 và lần lượt 15, 25, 30 điểm tổng. C16–20 cần E3 và tổng 50 điểm. Phải vượt phòng trước. Giữ lối vào đã mở trước khi nâng cấp. [Bảng phòng và lời giải](../Studies/PetLife/Assets/Training/README.md).

### Chơi lại theo từng bài · 17/12/2026

Độ khó có hai trục độc lập. Cấp chăm sóc và bài tiền đề mở kỹ năng mới. Hạng trong từng bài tạo biến thể của kỹ năng đã học. Có thể chơi Core Push ở hạng 5 rồi thử Switchback lần đầu ở hạng 1. Hạng không thay đổi sức mạnh, lực bật hoặc điều kiện tiến hoá của COghe.

| Đã thắng và nhận thưởng ở đề hiện hành | Lần tới | Phòng Slime | Các bài khác |
|---|---|---|---|
| 0 | Hạng 1 | Thoát đủ 32 hạt | Đề gốc để tập động tác |
| 1 | Hạng 2 | Thay cung của ba sao | Đổi bên, nhịp đầu hoặc mẫu câu đố |
| 2 | Hạng 3 | Ba sao, vùng bắt thu lại | Tăng độ chính xác, bài đôi có thể đổi động tác dẫn |
| 3 | Hạng 4 | Đổi tổ hợp ba vị trí | Đổi pha, độ dài hoặc thêm nhánh |
| 4 | Hạng 5 | Thu vùng bắt về 59 mm | Đề khó nhất trong giới hạn của bài |
| Từ 5 | Hạng 5 · Mix | Xoay vòng 8 bộ ba sao cho mỗi phòng | Tiếp tục đổi đề, giữ trần tốc độ và độ chính xác |

Hạng tăng khi thắng bài nâng hạng. Thử lại, tạm dừng và bỏ cuộc giữ nguyên đề. **Pause → Play original** giữ hạng của bài, vẫn nhận thưởng nếu đây là bài tập. Ở Campaign, chơi lại bản gốc cũng được ⅓ XP. Đủ ba sao khi về đích được +3 Drops cho mỗi lần thắng, trừ PracticeOnly. Lượt đang chơi dở từ bản cũ giữ mục tiêu gốc.

Ở phòng kính, sao nằm trên đường bay, không cản thân và có thể nhặt theo bất kỳ thứ tự nào. Chỉ dẫn ưu tiên nút vàng rồi lối ra. Cửa mở khi đã nhấn đủ nút. Thoát thiếu sao vẫn hoàn thành màn. Kỷ lục giữ số sao cao nhất của từng phòng. Khi thử lại, đặt lại sao và các nút. Các bài canh lực, vị trí, nhịp nới vùng trúng sau hai lần hụt liên tiếp tại một trạm. Bài tạo hình cho sửa từng ô và xoay tại chỗ. Không dùng giới hạn giờ, không cộng dồn độ khó do thua.

Mục tiêu khi thử với người chơi là hiểu vì sao phải đổi cách xử lý ở lượt hai, nhận ra ngay vùng có tác dụng và không ngại thử lại sau khi hụt. Theo dõi số lần thử, thời gian hoàn thành, số người tự quay lại và tỷ lệ chuyển về bài gốc theo bài và hạng. Chưa thể kết luận mức độ hứng thú từ lượt chạy máy.

[Xem đối chiếu 31 bài](../Docs/Verification/COghePetLife/OrbitTraining/review.html) · [Thông số và mã bài](../Studies/PetLife/Assets/Training/README.md)

### Cột mốc luyện tập

Từ E2, Train → Records tổng hợp 21 bài của ba nhóm và 40 phòng Campaign, mỗi nhóm có lối vào phù hợp. Mini games đếm riêng 36 thử thách. Bảng Campaign ghi thưởng trực tiếp theo trạng thái hiện tại.

### Một lượt được tính như thế nào

1. **Xem bài** miễn phí. Kiểm tra điều kiện lần nữa ở hành động hợp lệ đầu tiên. Ghi mã lượt và trừ 4 No, tối đa 3 Sạch và 6 Năng lượng cùng lúc, áp dụng cho cả 9 trò ngắn và 3 nhóm bài. Xem hướng dẫn hoặc chạm UI chưa trừ. Thoát trước hành động không mất gì.
2. **Trong lượt**, thử lại cùng bài sau hụt hoặc chọn Retry miễn phí, giữ mã lượt. Chuyển nền rồi quay lại cho tiếp tục từ trạm hoặc đầu bài đã trả phí. Chủ động bỏ bài sau khi đã bắt đầu thì kết thúc mã lượt, không thưởng. Nếu lỗi tải khiến không chơi được thì hoàn phí một lần. Không phát mệt giữa cú đang bay.
3. **Thưởng luyện tập.** Mỗi đơn vị cho +4 môn chính, +1 môn phụ và 5 Drops, kèm 1 tinh thạch trước E10. Lượt đầu ở E1 cho 2 đơn vị. Từ E2, lượt đầu đủ điều kiện trong mỗi 24 giờ cho 3 đơn vị, còn lại 1. Điểm phụ bổ sung ưu tiên môn yếu. Mỗi lượt nhận tối đa 2 XP luyện tập, kể cả có nhiều đơn vị.
4. **Nhận thưởng** một lần theo mã lượt. Campaign ghi XP, kỷ lục sao, Drops thưởng và tiến độ phòng. Thắng luyện tập lưu vật phẩm, chỉ số, lượt thưởng và kỷ lục trong cùng giao dịch.
5. Ba lượt đầu làm mẫu với mục tiêu lớn. Sau hai lần hụt cùng thao tác, cho xem cử chỉ mẫu, bài S1 có quỹ đạo. Không tự chơi hộ. Bỏ đếm ngược trong các bài học, không xếp hạng bắt buộc.

**Vì sao có điểm phụ?** Nếu chỉ thích bật nhảy, người chơi vẫn tự làm được các bài tập nhỏ để học thêm cách nén, uốn và giữ nhịp. 80% điểm có thể tiếp tục thuộc Linh hoạt. Chơi đa dạng được nhiều cách thể hiện hơn. Không bắt mọi bé tập đều để qua cửa.

## 4. Tiến hoá và kinh tế

**Mỗi hình thể có một quãng đời riêng.** Quà chăm mở đầu tính một đơn vị cho E1. E2 cần C04 và 4 đơn vị mới. Từ E3 tới E10, mỗi kỳ phải có ít nhất một lần nhận XP Campaign và đạt số đơn vị tập mới trong bảng. Có thể tích luỹ chỉ số nhưng không tích trước lần thắng Campaign của kỳ sau.

Để tiến hoá, COghe phải thức, đã hồi phục, ở ngoài lượt tập, đủ **ngày tối thiểu** và có **cả bốn thanh từ 60 trở lên**. Cấp chăm cùng XP, điểm tối thiểu từng môn và tổng bốn môn tính suốt đời. Đơn vị luyện mới chỉ tính trong kỳ hiện tại. Mỗi lần chốt, trừ đúng chi phí kỳ đó và đưa số lượt trong kỳ về 0. Giữ XP, điểm tập và tài nguyên dư.

**Người chơi phải nhận ra cùng một bé đang lớn.** E1 đứng thẳng hơn, mắt và nụ cười bắt đầu biến đổi. E2 chốt một trong 12 dòng sau những lượt tập tự chọn. Từ E3, dáng cơ thể phụ thuộc cả cách chăm ở kỳ đầu và nền tảng riêng của từng bé. E6 chốt một môn bổ trợ, tạo 36 tổ hợp cơ bản. Đột biến có thể đến một lần ở E5 hoặc E8. Các kỳ cuối phát triển tiếp những phần đã có. Xem [quy tắc tạo hình](pet-life/EVOLUTION.md) và [thử nghiệm cùng gene, cùng điểm, khác thứ tự luyện](../Docs/Verification/COghePetLife/EvolutionAtlas/review.html#compare).

**Điều đáng khoe là cách bé lớn lên.** Chẳng hạn, hai người cùng luyện Sức mạnh mở album cạnh nhau. Một người lật từ trang đôi vai mới nhô lên đến lúc bé chống hai nắm đấm lớn xuống sàn. Người kia khoe đôi càng vươn cao, mở rộng rồi cong ngược. Nhìn bóng ở E10 phải phân biệt được hai bé. Lần ngược về E2 phải thấy mầm của chính đặc điểm đó. Xem [quy tắc tạo dáng](pet-life/EVOLUTION.md#một-cá-thể-đi-suốt-chín-lần).

| Đích | Lv | XP tổng | Sàn mỗi môn | Tổng bốn môn | Đơn vị mới | Drops | Tinh thạch | Day tối thiểu | Ngày thực mẫu | Dấu hiệu để đội thiết kế đối chiếu sau khi mở |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
| E0 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | 1 | Giọt mực sơ sinh với hai tua cảm giác |
| E1 | 3 | 30 | 0 | 5 | 1 | 3 | 1 | 1 | 1 | Hatchling, dạng Pet Life đầu tiên với nụ cười răng nhọn |
| E2 | 3 | 50 | 1 | 25 | 4 | 12 | 4 | 1 | 1 | Nhú bộ phận đặc trưng hoặc bắt đầu nở khối thân |
| E3 | 6 | 150 | 3 | 60 | 7 | 21 | 7 | 2 | 2 | Mầm dài ra, thấy rõ hơn hướng vươn của chi hoặc dáng vai |
| E4 | 11 | 350 | 6 | 120 | 12 | 36 | 12 | 3 | 6 | Phân biệt rõ hơn dáng vươn cổ, xoè ngang hoặc tì thấp |
| E5 | 17 | 590 | 11 | 230 | 22 | 66 | 22 | 5 | 11 | Nét chính sang bậc hai nếu có. Khối thân tiếp tục phát triển |
| E6 | 25 | 910 | 19 | 390 | 32 | 96 | 32 | 8 | 19 | Một số bé nhú thêm nét phụ phù hợp với cơ thể và cách tập |
| E7 | 34 | 1270 | 30 | 610 | 44 | 132 | 44 | 12 | 30 | Thân trưởng thành hơn, tư thế nhấn vào nét chính |
| E8 | 49 | 1870 | 45 | 905 | 59 | 177 | 59 | 17 | 45 | Nét chính sang bậc ba nếu có. Dáng mở rộng hoặc vươn cao |
| E9 | 70 | 2710 | 65 | 1300 | 79 | 237 | 79 | 23 | 65 | Phát triển chi và tư thế gần mức trưởng thành |
| E10 | 86 | 3350 | 89 | 1790 | 98 | 294 | 98 | 30 | 90 | Dáng trưởng thành phô trọn nét riêng. Có bé đồ sộ nhờ vai và giáp, có bé xoè tới bốn cặp vây |

**Tương thích.** Khi nạp hồ sơ v1/v2 đã đạt ít nhất E2, giữ bảng ngưỡng cũ đến E9 để bảo toàn chi phí và số lượt còn lại. Hồ sơ E0 và E1 chuyển sang bảng mới. Tặng bù đồ chơi của kỳ đã qua, giữ nguyên ví, lượt đang chơi và ký ức. Lưu v3 ghi lại lựa chọn bảng.

**Đọc hai cột ngày.** Day tối thiểu là điều kiện trong game. Ngày mẫu lấy từ [PetCampaign](../Tools/Tests/PetCampaign.cs) sau E2, mỗi ngày hai phòng và hai lượt luyện xen kẽ, chăm khi cần, ngủ một lần. Đổi môn hoặc chuyên Sức mạnh đều đạt E9 ngày 65 và E10 ngày 90. Lịch tính cả buổi đầu trong [PetTrainingEconomy](../Tools/Tests/PetTrainingEconomy.cs) đạt E10 ngày 91 với bốn lượt thắng/ngày.

**Số lượt trước khi cần ngủ.** [Mô phỏng năng lượng](../Tools/Tests/PetTrainingEconomy.cs) với cờ `--session` tính táo miễn phí, phơi nắng đủ 30 năng lượng và không hao theo thời gian trong phiên. Sau E2 còn 72, đủ 17 lượt với nắng. Khi ngủ đủ và có nắng, bé chơi được 21 lượt. Cả hai trường hợp nhận tối đa 8 XP luyện tập trong 24 giờ.

**Ví tiền.** Mỗi đơn vị cho 5 Drops, để dành tối đa 3 Drops cho tiến hoá kế tiếp. Từ lúc nở tới E10 cần tối thiểu 358 đơn vị gồm phần quà ban đầu. Mười lần biến đổi tiêu 1.074 Drops và 358 tinh thạch. Nếu đạt đúng 358 đơn vị và không mua gì thì còn 716 Drops.

**Giữ bí mật.** Màn tiến hoá chỉ hiện COghe hiện tại, các ngưỡng, số đã đạt và chi phí. Khi đủ, giữ “Hold to evolve” một giây. Game kiểm tra lại, lưu giao dịch rồi mới chạy [hoạt cảnh nở trứng](pet-life/EVOLUTION.md#4-đạo-diễn-lần-lột-xác). Bỏ qua hoặc xem lại từ album không làm đổi kết quả hay trừ tiền lần nữa.

**Chân dung trong Album.** Mở máy ảnh ở trang đã đạt. Chọn Solo hoặc Then & now để đặt một kỳ trước bên cạnh kỳ đang xem. Vuốt để xoay cả hai. Hình thái, màu gốc, thời gian và dải chấm môn trội lấy từ hồ sơ. Khi có màu nhuộm khác màu tự nhiên, có thể đổi cách hiển thị mà không đổi bản lưu. Save photo chỉ lấy vùng chân dung 2:3, loại điều khiển và mã cá thể. Người chơi quyết định có đem ảnh đi khoe hay không. [Ảnh chụp và cách kiểm tra](../Docs/Verification/COghePetLife/GrowingTogether/review.html).

**Hồ sơ v10.** Giữ quyền chơi, hạng, ví và album. Kết thúc lượt đã tính tiền trước nâng cấp theo điều kiện cũ đúng một lần. Hồ sơ E1 đã nhận thưởng C04 theo luật cũ giữ ngưỡng E2 cũ 30 XP. Không nhân đôi XP cho phòng đã thưởng. Hồ sơ đã đạt E2 trở lên có miễn điều kiện Campaign của kỳ chuyển đổi.

**Chuyển hồ sơ sang v9.** Giữ nguyên bậc đã đạt, gen từng trang album, điểm, ví, số lượt, các mốc XP và ký ức chăm sóc đã lưu. [Bộ đọc hồ sơ](../Studies/PetLife/Assets/Model/PetArchive.cs) thêm ngày của bé, thời gian bắt đầu ngủ và chi phí năng lượng của lượt đang chơi. Khi đọc bản cũ lần đầu, áp dụng các quy tắc sau.

- Tính tuổi từ lúc nở đến lần lưu cũ bằng `1 + floor((Now − Born) / 86400)`. Hồ sơ chưa nở dùng 1. Nếu số này thấp hơn ngưỡng ngày của bậc kế tiếp, lấy luôn ngưỡng ấy. Tại bậc cuối dùng mốc ngày của chính bậc đó. Một bé E2 vừa cập nhật được ít nhất Day 2. Sau chuyển đổi, chỉ ngủ trọn mới tăng ngày.
- Giấc đang ngủ giữ nguyên hạn kết thúc và thời lượng gốc một giờ. Lượt tập dở giữ chi phí cũ 12 để hoàn đúng số nếu gặp lỗi. Lượt tính phí mới dùng 6.
- Lượt nắng đã dùng trong cửa sổ 24 giờ tính tại thời điểm lưu cũ được xem là đã dùng cho ngày hiện tại, kể cả khi chỉ hồi ít điểm. Nếu đã đủ 24 giờ tại thời điểm lưu hoặc chưa dùng, bé có một lượt. Những hồ sơ trước v6 chưa có dữ liệu hạn mức nắng và XP tập nên nhận đủ suất.
- [Kiểm thử lưu và khôi phục](../Tools/Tests/PetLife.cs) đối chiếu cả hai phía của mốc 24 giờ, một lượt tập dở qua hai lần lưu và giấc ngủ còn đếm dở.

**Sau E10.** COghe ở lại hình thái trưởng thành. Người chơi vẫn có thể chăm, tập, nhuộm màu và xem lại album. Mỗi lần thắng tiếp tục cộng 4 điểm môn chính, 1 điểm môn phụ và 5 Drops. Dừng cấp tinh thạch và trích quỹ. Bảng E10 mở thẳng ảnh đôi, Album và thành tích. Nếu bốn nhu cầu đã ổn, lời mời ở Home mở lại khoảnh khắc bé lớn lên.

## 5. Những điều còn cần chứng minh với người chơi

**Buổi đầu.** Đo từ lúc mở game tới cuối hoạt cảnh E1, E2. Ghi riêng số lần thử lại, số người biết chơi quà vừa mở và số người nhận ra đặc điểm mới khi bỏ nhãn cấp. Kiểm tra họ có tìm thấy nút xem lại và hiểu rằng xem lại không tốn tài nguyên.

**Nuôi lâu dài.** Đặt các bé cùng môn cạnh nhau, giấu màu, nhãn tuổi và hiệu ứng. Chủ có nhận ra bé nhà mình trong nhóm? Nhìn hai dáng E9 và E10, họ có chỉ được dáng lớn hơn và chi tiết khiến họ muốn khoe? Thử cả dáng chỉ hai mắt với bộ vai lớn, dáng có một chi nổi bật và dáng pha trộn. Dùng lịch tập một môn, đổi môn giữa chừng và hồ sơ từ bản cũ. [Bảng kiểm](pet-life/CHECKS.md) tách các phép tính đã chạy khỏi trải nghiệm cần quan sát.

**Câu hỏi khi xem buổi thử.** Nếu giấu các con số, người chơi có đọc được COghe đang cần gì? Sau khi lớn, họ có tự tìm món đồ muốn thử lại? Khi đưa ảnh cho bạn, họ nói về màu da hay kể một chuyện hai đứa đã cùng làm? Câu trả lời quyết định đợt tiếp theo ưu tiên thêm đồ, thêm trò hay làm lại dáng.
