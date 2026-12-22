# COghe · Từ phòng tập đến hành trình vượt phòng thí nghiệm

> Bản phân tích trước triển khai, gồm số liệu thử trên mô hình cũ. Dùng [kết quả bản chạy](../../../Docs/Verification/COghePetLife/Campaign/README.md) và [kế hoạch C11–30](../CAMPAIGN_EXPANSION.md) để tiếp tục phát triển.


**Đề xuất thiết kế và kiểm chứng số học cho Pet Life.** Áp dụng cho nhánh `codex/coghe-pet-life`, bản làm việc trên nền `978076a5`. Chưa thay đổi bản chơi, dữ liệu lưu hoặc [GDD 1.5](../../COGHE_PET_LIFE_GDD.md). Các mốc thời gian trong buổi đầu là mục tiêu thử với người thật.

## 1. Quyết định nên thử

**Campaign chỉ thưởng XP và mở đường đi tiếp.** Qua phòng kể cả bằng đường tắt được đúng 0 điểm Linh hoạt, 0 điểm ba hệ còn lại, 0 Drops và 0 tinh thạch. Không chọn môn thưởng phụ sau chiến thắng. Việc bấm nút, nhảy nhiều hay hoá chìa khoá trong phòng cũng không ghi vào lịch sử luyện tập.

| Hoạt động | Điều người chơi muốn làm | Kết quả |
|---|---|---|
| Chăm sóc | Hiểu COghe đang cần gì, giúp nó khoẻ và vui | Hồi nhu cầu, giữ dấu ấn chăm sóc trong ngoại hình và hành vi, ít XP |
| Luyện tập | Chọn môn mình thích, chơi trò ngắn, thấy COghe giỏi hơn | Điểm chuyên môn, Drops, tinh thạch và ít XP |
| Campaign | Tìm cách vượt một phòng mới bằng chính con mình nuôi | Nhiều XP, qua phòng, lên cấp và mở nội dung |
| Tiến hoá | Thấy kết quả tích luỹ của cả ba hoạt động | Hình thái, cá tính và ký ức mới. Vẫn giữ bí mật kết quả tới lúc nở |

**Khoảnh khắc đáng làm nhất.** Hai người cùng tới một hành lang. Một con bám trên dải kính rung đủ lâu để đợi luồng gió thuận. Con kia lách vào hốc, chép hình chìa khoá rồi mở cửa bảo trì. Cả hai vẫn phải kích hoạt lõi cuối. Khi xem bạn chơi, người nuôi nhận ra ngay có cách khác để giải. Thưởng XP bằng nhau ở cả hai đường.

### Điểm mạnh và điều có thể phá hỏng ý tưởng

- Campaign cho người chơi một đích dễ nhớ khi mở game ngày mai. Một lần luyện có giá trị khi người chơi nhận ra mình vừa làm được điều gì ở phòng kế tiếp. Cho xem COghe bám chắc hơn hoặc vươn được tới bệ phụ ngay trong phòng.
- Quyết định chọn môn ảnh hưởng cả cách vượt phòng lẫn dòng tiến hoá. Ép tất cả cùng tập một môn trước E2 sẽ làm mất điểm riêng của mỗi con.
- Bắt ăn, tắm, chơi, ngủ rồi thắng đủ bốn môn mỗi khi muốn chơi một phòng dễ biến thú cưng thành danh sách việc phải làm. Chỉ chặn nhu cầu cấp thiết và ngưỡng kỹ năng thực sự dùng trong phòng.
- Nếu qua phòng chỉ tốn thêm thời gian chờ sau khi thất bại, người chơi sẽ quy lỗi cho game. Thua phải cho thấy vướng ở đâu và cho thử lại ngay.
- Chi phí lớn nhất nằm ở **số thử thách đủ khác nhau**. Việc đổi tên tab giải quyết được rất ít nếu sau hai buổi người chơi đã hết thứ để khám phá.

Bốn nghiên cứu của [Ryan, Rigby và Przybylski](https://selfdeterminationtheory.org/SDT/documents/2006_RyanRigbyPrzybylski_MandE.pdf) cho thấy cảm giác có quyền chọn và có năng lực liên quan đến niềm vui khi chơi. [Thí nghiệm của Lomas và cộng sự tại CHI](https://research.tudelft.nl/en/publications/is-difficulty-overrated-the-effects-of-choice-novelty-and-suspens/) gợi ý có lợi khi cho tự chọn thử thách vừa sức và đưa điều mới vào từng đợt. Nghiên cứu sau dùng game giáo dục. Với COghe, đây là lý do để thử một đường chuẩn và một phương án phụ. Chưa có dữ liệu để dự đoán D1 hay D7.

## 2. Những chỗ phải tách trong bản hiện hành

| Phát hiện trong dự án | Hệ quả khi đưa lên campaign |
|---|---|
| [10 bài Linh hoạt](../../../Studies/PetLife/Assets/Training/README.md#L25) gồm 7 phòng Slime theo thứ tự S1, S5, S6, S13, S4, S11, S18 và 3 bài Drift Pads, Star Catch, Slipstream. [Candy Vault](../../../Studies/PetLife/Assets/Arcade/CandyVault.cs) là trò riêng trong nhóm bốn mini game | Dùng 10 bài làm nguồn nội dung. Bảy phòng giữ thao tác kéo, ba bài leo tầng là các chặng đổi nhịp. Candy Vault có thể giữ trong kho trò cũ. Tách hẳn loạt Linh hoạt mới. Không kéo 65 màn Spatial vào bản nuôi pet |
| [Mở đầu](../../../Studies/PetLife/Assets/Model/PetLifeModel.cs#L100) trả thưởng theo luồng riêng. Ba phòng hiện cho tổng 5 Drops, 1 tinh thạch, 1 lượt thắng và bộ điểm [1,2,1,1], không cho XP | Sửa cả luồng giới thiệu và [bảng thưởng đầu game](../../../Studies/PetLife/Assets/LifeGlassStory.cs#L55). Nếu chỉ sửa thưởng thường, ba phòng đầu vẫn cộng điểm hệ |
| [Điều kiện mở](../../../Studies/PetLife/Assets/Model/PetLifeModel.cs#L476) ưu tiên phòng 4 ở Lv3, phòng 5 vẫn Lv14, tiếp theo Lv17 và Lv25 | Lv3 cần 30 XP, Lv14 cần 470. Chênh **440 XP** trước khi tính thưởng phòng 4. Gỡ bảng cấp của bài tập khỏi tuyến chính |
| [Thưởng hiện hành](../../../Studies/PetLife/Assets/Model/PetLifeModel.cs#L577) cộng 4 điểm môn chính và 1 điểm phụ. [Dòng cơ thể](../../../Studies/AbyssPlay/Assets/Lineage.cs#L218) xét phần tăng giữa E1 và E2, nhánh lai xét phần tăng từ E2 tới E6 | Cộng Agility cho mọi người chơi campaign sẽ làm lệch cả 12 dòng. Một trận chính không được cập nhật điểm, môn cuối, điểm phụ, số buổi tập hay lịch sử luyện |
| [Lời nhắc ở Home](../../../Studies/PetLife/Assets/LifeInvitation.cs#L23) đang dẫn người thiếu XP về chăm hoặc tập. [Kịch bản sau E1](../../../Studies/PetLife/Assets/LifeFirstSteps.cs#L28) chỉ gợi ý phòng 4 | Dùng một phép kiểm tra chung cho Home, thẻ phòng, nút tiếp sau thắng và quay lại sau khi chăm. Thiếu XP thì chỉ thẳng tới phòng hoặc nhiệm vụ còn XP |
| [Điều kiện tiến hoá](../../../Studies/PetLife/Assets/Model/PetState.cs#L97) ghép số thắng, tổng điểm, từng hệ, tinh thạch và Drops. E9 cần Lv70, 2.710 XP, 1.300 tổng điểm, mỗi hệ ≥65, riêng chặng cuối 79 lượt được ghi công, 79 tinh thạch và 237 Drops | Rút thưởng tài nguyên khỏi campaign làm thiếu nguyên liệu nếu giữ nguyên phần thưởng bài tập. Cần tách số trận thực chơi, tiến độ rèn luyện và lần thắng campaign |

## 3. Buổi đầu và cách mở phòng

| Mốc mục tiêu | Người chơi trải nghiệm | Luật thử |
|---|---|---|
| 0–3 phút | Intro có thể bỏ qua, vào ngay S1 → S5 → S6. Học bật, lọt khe, bật liên tiếp | +8 XP mỗi phòng. Giữ No 45 → 24, không chặn bằng chỉ số. Đến phòng 4 bé lắc đầu vì đói |
| Phút 3–5 | Cho táo, tắm, chơi bóng, thấy COghe sẵn sàng biến đổi | Mỗi chăm đúng +2 XP. 24 + 6 = 30 XP, đủ Lv3. Hồ sơ mới nhận **một lần** bộ khởi đầu khi hoàn tất hướng dẫn chăm, gồm [1,2,1,1], 5 Drops, 1 tinh thạch và 1 đơn vị luyện. Đây là phương án giữ nguyên ngưỡng E1 cùng lịch sử ban đầu. Không cấp lại cho hồ sơ đã nhận bộ cũ |
| Phút 5–10 | Sau E1 tự chọn một trong bốn môn rồi trở lại phòng 4, hoặc qua phòng 4 trước rồi tập. Thấy tác dụng của môn đã chọn | Phòng 4 +20 XP. Buổi nhập môn tự chọn cho 2 đơn vị luyện, tổng điểm từ 5 lên 15. Đủ 50 XP, yêu cầu C4 và buổi tập, đạt sức khoẻ thì lên E2. Quyền chọn môn luôn có trước khi chốt dòng |
| Sau E2 | Phòng 5 mở ngay khi đã qua C4, đạt E2 và đủ sức. Các phòng sau lần lượt giới thiệu một luật rồi dùng lại trong tình huống khác | Không nhảy thẳng đến yêu cầu Lv14. Nếu thay đổi lực ở C4, phải có lựa chọn dùng lực gốc. Chỉ bắt đầu thử dấu bám giới hạn và đường tắt ở phòng sau khi đã dạy thao tác |

**Cách ra quyết định khi bấm Chơi tiếp**

1. Có lượt đang dở thì tiếp tục đúng lượt đó. Nếu đang chờ nhận thưởng thì giải quyết đúng một lần.
2. Nếu đang ngủ hoặc kiệt sức thì chỉ đường phục hồi hiện có. Ngoài hướng dẫn, thử giữ ngưỡng No ≥25, năng lượng ≥6. Chỉ trừ 6 năng lượng và 4 No ở động tác hợp lệ đầu tiên. Giữ thử lại miễn phí cùng lượt. Tâm trạng và sạch sẽ thay đổi biểu cảm, dấu ấn chăm sóc và điều kiện tiến hoá. Không đảo hướng tay hay giấu gợi ý cứu kẹt.
3. Phòng 4 chấp nhận nền tảng đã có sau E1. Phòng 5 thử yêu cầu tổng 15 và một buổi tập tự chọn. Về sau mỗi cổng chỉ kiểm tra thêm tối đa một kỹ năng có ích thật sự. Ví dụ màn có nước cần Sức bền 4, đang có 1 thì đề xuất đúng một bài Bubble Dive cơ bản đã mở. Nếu cách mặc định không cần biến hình thì Sáng tạo chỉ là điều kiện của nhánh phụ.
4. Khi thiếu điều kiện, hiện con số còn thiếu và một nút tới đúng hoạt động miễn phí. Xong hoạt động, nút chính đưa về đúng phòng. Không tự tiêu năng lượng. Kiểm tra đường mở khoá với cả bốn lựa chọn môn đầu, kể cả khi hết tiền, hết lượt nắng, chơi offline, bỏ game rồi quay lại.
5. Giữ bốn nhu cầu ≥60 khi tiến hoá, các mốc ngày nuôi và nhịp ngủ. Ngày nuôi tăng khi ngủ xong. Các giới hạn 24 giờ dùng thời gian thực đã trôi, không làm mới bằng ngủ nhanh. Cho thấy điều kiện đang thiếu, giữ kín hình thái tương lai.

## 4. Linh hoạt trở thành sân chơi phản xạ của COghe

**Chọn hai trò làm trước là Hắt xì! và Chớp lưỡi.** Một trò tận dụng độ đàn hồi toàn thân, trò kia dùng lưỡi, ánh mắt và phản ứng vui nhộn. Một tay chơi dọc, mỗi lượt thử 20–40 giây. Nhìn COghe là biết đang điều khiển gì. Theo [hướng dẫn điều khiển cảm ứng của Apple](https://developer.apple.com/design/human-interface-guidelines/game-controls), ưu tiên chạm trực tiếp và phản hồi vẫn nhìn được khi ngón tay che điểm chạm.

| Trò được đề xuất | Một thao tác chính | Màn sau thay đổi gì | Phần thưởng cảm xúc |
|---|---|---|---|
| **Hắt xì! · Achoo!** | Chạm giữ để ép COghe thành vũng mực dưới luồng khí của robot dọn phòng. Nhả đúng lúc để bật lên hứng bánh | Luồng đơn → hai luồng cách nhịp → nhả giữa hai luồng để hứng bánh → robot đổi độ cao có báo trước | Trúng gió thì bé dính bẹt lên mặt kính, hai mắt trượt xuống rồi bé tự bóc mình ra |
| **Chớp lưỡi · Snack Snap** | Chạm vào món đang bay qua đúng lúc nó vào tầm lưỡi. Mắt bé liếc về món sắp tới | Món chậm → hai phía xen kẽ → món nảy khỏi đĩa → chọn đúng thời điểm giữa hai món giao nhau | Lưỡi co như dây thun, hai má phồng lên. Hụt thì bé tự liếm trúng trán |
| **Vũ điệu xúc tu · Tentacle Beat** | Vuốt một trong ba hướng theo nhịp cánh tay mực đang vẫy | Nhịp đều → đổi bên → nghỉ một nhịp → nối chuỗi ngắn. Có tín hiệu hình cho người tắt tiếng | Các tay mực xoắn vào nhau rồi bung thành động tác kết bài. E0 có tay tạm bằng chất lỏng |
| **Thạch lắc · Jelly Juggle** | Rê COghe ngang dưới trái bóng để hất bóng bằng đầu | 3 lần đỡ → bóng nảy lệch → bóng có nhịp nảy khác → chọn vị trí để bóng chạm chuông | Cơ thể lõm theo lực, căng phồng trở lại. Bóng rơi thì chìm trong đầu rồi bật ra sau lưng |
| **Đèn chớp phòng lab · Freeze Flash** | Chạm một lần để đổi giữa nhảy múa và đứng hình trước khi máy ảnh chớp | Một ảnh → loạt ba ảnh → đèn báo ở các góc khác nhau → đổi chu kỳ giữa các lần chụp | Ảnh cuối giữ đúng khoảnh khắc méo mặt. Có thể lưu vào album cục bộ nếu người chơi chọn |

Quy tắc chung cho năm trò đề xuất

- Mở hai trò đầu từ E1 để đã có lựa chọn luyện Linh hoạt. Mở dần trò mới theo mốc đã tới, cho thử miễn phí trước. Giữ kỷ lục Candy Vault ở mục trò cũ. Loại yêu cầu phải qua 7 phòng kính mới được tập Linh hoạt.
- Hạng đầu cần 3 pha thành công, tiếp theo 5, 7, 9. Cho tập tín hiệu mới trước khi tăng tốc. Lỡ một pha mất chuỗi, giữ những pha đã hoàn thành ở hạng nhập môn. Thưởng cơ bản bằng nhau cho các trò dài tương đương. Chơi xuất sắc cho thêm biểu cảm và huy hiệu kỷ lục.
- Điểm **Linh hoạt** đến từ luyện tập. Tách điểm thành tích như chuỗi liên tục và kỷ lục khỏi sức mạnh trong campaign. Kẹo, bánh và bóng là đạo cụ, không thay đổi chỉ số No hoặc lịch sử chăm. Chế độ giảm chuyển động giữ nguyên cửa sổ chạm.
- Phân biệt các hệ qua động từ. Sức mạnh là gây lực, Linh hoạt là phản xạ đúng lúc, Sáng tạo là nhận ra quy luật hoặc đổi hình, Sức bền là duy trì nhịp qua một quãng dài. Mỗi trò Linh hoạt phải có thể hiểu sau một lần COghe làm mẫu, không cần đọc hướng dẫn.

## 5. Bốn môn ảnh hưởng ra sao trong campaign

Người chơi ở mức tối thiểu phải qua được đường chuẩn. Người đã tập nhiều có thêm biên độ sửa sai hoặc đường đi khác. Thông số dưới đây là điểm bắt đầu cho bản thử vật lý. Chưa dùng để sản xuất màn.

| Môn | Trải nghiệm đề xuất | Giới hạn để bảo toàn lời giải |
|---|---|---|
| Sức mạnh | Trên **dải kính rung có đánh dấu**, các đầu bám lần lượt tuột. Thử 3 giây ở mức cơ bản, tới 5 giây khi đủ mạnh. Mắt bé nhìn điểm đáp, vệt bám ngắn dần và phát tiếng tách trước khi rơi | Kính thường, kể cả trần, luôn bám ổn định. Lớp trơn vẫn trượt ngay. Đếm sau khi bám chắc, dừng khi ngắm hoặc pause, không hồi bằng chạm nhả liên tục. Rơi về bệ an toàn và chỉ hồi ở bệ nghỉ. Đóng băng cả pha nguy hiểm khi ngắm nếu có thể lợi dụng việc đợi quạt |
| Linh hoạt | Giữ cú kéo quen tay tới vạch lực cũ. Sau vạch này có thêm một đoạn kéo ngắn cho cú bật xa, thử tối đa +5% tốc độ. Vẽ đường ngắm theo đúng lực | Tốc độ gốc 1–3,4 m/s. Không giảm lực gốc. Tăng 5% tốc độ có thể tăng tầm ngang khoảng 10,25% trong bài toán ném xiên cùng độ cao, chưa tính gió và va chạm. Phải đo với hạt thật và kiểm tra mép màn hình. Bài leo bục dùng cửa sổ đáp riêng |
| Sức bền | Thử dưới nước trước, thanh khí biểu diễn bằng bong bóng trên thân. Có hốc thở. Lấy thời gian hành trình cơ bản đo được rồi thêm khoảng an toàn. Tập tốt cho thêm tối đa 30% dự trữ. Qua vùng nóng áp dụng sau | Một thanh cho cả cơ thể. Chỉ tính lúc phần lõi vào vùng, ngưỡng ra khác ngưỡng vào để không nhấp nháy. Cạn thì quay về hốc an toàn gần nhất, giữ tiến độ cơ quan hợp lệ. Thử vùng có hiệu ứng trước khi đầu tư mô phỏng chất lỏng |
| Sáng tạo | Thấy biểu tượng ổ khoá, bám vào mẫu, chạm để COghe kéo mình thành chìa, xoay rồi trượt qua cửa phụ. Có thể thay bằng nêm giữ cửa ở phòng sau | Điểm biến hình do tác giả đặt, có đường bật qua tường cho mọi người. Hai nhánh gặp nhau trước chốt cuối. Dùng trạng thái cơ quan và hình ảnh riêng, giữ nguyên khối lượng và số hạt. Có hành động huỷ an toàn, không cộng chỉ số Sáng tạo khi dùng |

**Cách tính thử.** Mỗi phòng khai báo mức tối thiểu và mức hưởng trọn lợi ích cho từng hệ có liên quan. Nếu hai mức khác nhau, dùng `t = clamp((điểm − tối thiểu) / (mức đủ − tối thiểu), 0, 1)` rồi nội suy mức hỗ trợ. Hệ không dùng thì t bằng 0. Điểm luyện tiếp tục tăng nhưng lợi thế vật lý có trần. Cố định thông số theo lượt trước khi trừ phí, không đổi vì nhu cầu suy giảm, vì E9 nhiều xúc tu hơn hay vì FPS thay đổi.

### Cách thử ngay trên những phòng đang có

- **C1–C3** giữ nguyên vật lý để làm mốc đối chứng. S5 giữ đúng vị trí thứ hai. C4 thử cổng vào, thưởng XP và quay lại từ màn chăm trước khi thêm biến thể.
- **Glass Well, S4** có bảy điểm bám từ đáy lên trần. Cho thử dải rung ở một đường phụ có bệ đỡ. Cảnh báo trước khi hết sức. Không biến cả giếng thành cuộc đua.
- **Tailwind, S11** có sáu điểm kích hoạt trước quạt. Thử cú bật tăng tầm chỉ ở vùng sau khi quạt mở. Bật mạnh từ đầu không được bỏ qua mạch.
- **Updraft, S18** kiểm tra luồng gió dọc và góc camera. Chưa trộn thêm nước hoặc biến hình cho tới khi mỗi cơ chế có một bài dạy và một bài tự vận dụng.
- **Ba bài leo tầng** dùng bộ [DriftPads](../../../Studies/PetLife/Assets/Training/DriftPads.cs) với thời gian bay 0,73 giây. Giữ cách chơi và camera bám dọc, tách thành chặng đổi nhịp, giới thiệu lại từ nhịp dễ. Mọi chặng campaign đều theo luật XP thuần.

## 6. Mô phỏng cân bằng

### Giả thuyết kiểm thử

- Chương mở đầu như mục 3. Từ C4 cho 20 XP lần đầu. Với phương án `mix`, sau 10 màn đầu, thử thách mới đầu tiên trong cửa sổ 24 giờ cho 20 XP, những mục tiêu khác cho 8 XP. Nhấn Retry hay nhận lại một mục tiêu đã trả thưởng không tạo XP. Trong mô phỏng mỗi C ở `mix` giả định có sẵn một mục tiêu hợp lệ. Đây là giả định mạnh nhất.
- Chăm đúng cho 2 XP mỗi 30 điểm hồi thật, tối đa hai lần mỗi nhu cầu trong 24 giờ. Luyện từ E2 cho 2 XP mỗi lần trong bốn suất 24 giờ như code cũ. Cả hai vẫn có tác dụng chính khi hết suất XP.
- Mỗi đơn vị luyện cho 4 điểm môn chính, 1 điểm môn phụ, 5 Drops và 1 tinh thạch. Giữ 3 Drops dự trữ tiến hoá khi cần. Buổi đầu sau E1 cho hai đơn vị. Từ E2, thử **buổi đầu được ba đơn vị luyện, sau 24 giờ mới nhận lại ưu đãi này**, các lần khác một. Phần phụ tự bổ sung vào môn yếu nếu có nhiều đơn vị. Ưu đãi độc lập với số màn chính đã thắng. Khi triển khai cần chốt quy tắc chọn điểm phụ ở UI và kiểm tra tác động lên nhánh lai.
- Dùng đơn vị luyện để kiểm tra công sức mỗi giai đoạn, lưu riêng số trận thật. Giữ các điều kiện ngày, nhu cầu, tài nguyên, điểm từng môn và tổng điểm. Mô phỏng thêm điều kiện từ E2 cần ít nhất một chiến thắng campaign có ghi công kể từ lần tiến hoá trước. Điều kiện này **chỉ được bật khi có bảo đảm luôn có bài để chơi**.
- Hồ sơ mới, hai phiên cách 12 giờ, ngủ mỗi tối, dùng chăm miễn phí, không mua sắm. Mỗi C hay T là một lượt thành công sau hướng dẫn. Ngày đầu giữ cách đếm của bài thử cũ. Lịch lặp lại sau E2. Không ước lượng phút chơi từ các ngày mô phỏng.

### Kết quả

Mô hình gốc với bốn lượt thắng mỗi ngày đạt E9 ở ngày 65, nhận 4.240 XP chăm và 514 XP tập. Khoảng 89% XP do chăm. Khi thay đổi vai trò mà giữ mỗi buổi tập chỉ trả một đơn vị, lịch hai màn chính và hai bài tập sẽ cần **130 ngày**. Nếu chỉ một bài tập và ba màn chính thì cần **258 ngày**.

| Số lượt thành công mỗi ngày | E3 | E6 | E9 | Tỷ trọng XP campaign | Cấp khi đạt E9 |
|---|---:|---:|---:|---:|---:|
| 1 chính + 1 tập | 4 | 28 | 90 | 59,5% | 78 |
| 2 chính + 2 tập | 3 | 21 | 67 | 62,9% | 78 |
| 3 chính + 1 tập | 4 | 28 | 90 | 71,0% | 118 |
| 1 chính + 3 tập | 3 | 23 | 69 | 52,3% | 70 |
| 4 chính + 2 tập | 2 | 20 | 66 | 71,5% | 106 |

Các hàng trên thuộc `mix`, luân phiên bốn môn. Lịch 2+2 nhận 1.920 XP campaign, 262 XP tập và 870 XP chăm. Đã kiểm tra cả hồ sơ chỉ thích tập Sức mạnh, vẫn tới E9 theo lịch này trong mô hình nhờ cơ chế bù môn yếu. Điều đó chưa chứng minh mọi cổng kỹ năng trên bản đồ sẽ qua được.

**Ba kết quả dễ bị bỏ sót**

1. Nếu chỉ có 7 phòng ghi công một lần, lịch 2+2 dừng ở E3. Với 10 màn dừng ở E4. Các lượt đã qua trước khi lột xác không thoả điều kiện thắng mới sau lột xác. Chỉ trao XP lần đầu cho cả 10 màn cũng chỉ sinh 164 trong 2.710 XP tối thiểu. Cần thử thách chơi lại được hoặc ghi nhận tiến độ chiến dịch tích luỹ.
2. Lịch 2+2 dùng **132 chiến thắng chính sau ba phòng đầu**. Với 10 màn gốc, 125 lượt phải tới từ bài bổ sung hoặc biến thể. Có thể luân phiên đường sao, đường tắt, bố trí luồng gió và điểm nghỉ đã kiểm thử. Cần luôn có một lựa chọn vừa sức không đòi kỹ năng phụ. Cho thử lại tự do nhưng chỉ cấp XP một lần mỗi mã mục tiêu trong đợt. Nếu kho cạn, cấp một thử thách ôn tuyến chuẩn có thể hoàn thành ngay để tránh khoá cứng. Không yêu cầu xem quảng cáo để mở đường.
3. Người chỉ chơi một phần sau E2 dừng ở E2 trong mô hình. Người chơi ba màn chính, một bài tập lên tận Lv118 khi đạt E9 dù mốc chỉ cần Lv70. Phải theo dõi chênh cấp với mốc tiến hoá, tránh để lên cấp nhiều mà không mở được gì. Nên thử đường XP sau Lv25 dài hơn, hiển thị riêng tiến độ rèn luyện và giới thiệu đúng một hoạt động đang thiếu. Chưa đưa thay đổi đường XP này vào bảng kết quả.

[Toàn bộ 84 kịch bản](results.csv) · [Mã chạy lại](probe.py). Sáu phương án × bảy lịch × hai kiểu chọn môn. `base5` một đơn vị mỗi buổi, `double` hai đơn vị, `first3` tăng buổi đầu và mọi C hợp lệ 20 XP, `mix` đổi thưởng theo mục tiêu nêu trên. `sevenOnly` và `tenOnly` ngừng cấp XP chính sau khi hết bài. Cột ngày bằng 0 nghĩa là chưa đạt trong 365 ngày. Lịch `CTCT` là hai màn chính xen hai bài tập.

**Phạm vi đo.** [Bộ thử gốc](../../../Tools/Tests/PetTrainingEconomy.cs) chạy với đồng hồ giả. Script tạo bản sao tạm của model C# để thay công thức, dùng phòng 4 làm đại diện cho các lần thắng chính và bài arcade cơ bản làm đại diện cho tập. Có kiểm tra điểm, ví, môn quyết định hình thái E2, nhu cầu và nhịp ngủ. Không mô phỏng thao tác vật lý, tỷ lệ thất bại, thời gian chơi, cổng kỹ năng phòng mới, ghi dữ liệu thật hoặc hành vi quay lại của người chơi. Các ngày trong bảng là kết quả tính toán, không phải số liệu retention.

## 7. Rủi ro kỹ thuật và phương án xử lý

| Ưu tiên | Rủi ro có bằng chứng | Xử lý và điều kiện nghiệm thu |
|---|---|---|
| P0 | [LifeTrain](../../../Studies/PetLife/Assets/LifeTrain.cs#L88) đang dùng `skill == 1 && lesson < 7` để đi vào phòng kính. [PetLifeModel](../../../Studies/PetLife/Assets/Model/PetLifeModel.cs#L577) đi chung một đường trả thưởng | Tách loại lượt Campaign, Training và Practice, có mã lượt, mã bài, mã mục tiêu ổn định. Giao dịch campaign chỉ tăng XP và tiến độ, bỏ bảng chọn điểm phụ. Kiểm tra cả màn thưởng hướng dẫn, trận đang chờ và khi ứng dụng bị đóng giữa lúc nhận |
| P0 | [PetArchive v9](../../../Studies/PetLife/Assets/Model/PetArchive.cs#L13) giới hạn 16 KiB, XP chẵn, 31 ô cũ khớp bit đánh dấu. Thay thứ tự sẽ nhận nhầm bài. [Mốc mở cũ](../../../Studies/PetLife/Assets/Model/PetLifeModel.cs#L488) kiểm tra toàn bộ bài trước | Giữ nguyên số ô cũ, thêm phiên bản lưu với danh sách ID riêng. Chuyển từng mã S và từng bài bục, bỏ phụ thuộc mở khoá giữa hai danh mục. Bảo toàn album, vật phẩm, các tệp lưu dự phòng và quyền đã mở. Đánh dấu thưởng cũ đã xử lý, không cấp lần hai. Lượt đã trả phí trước nâng cấp kết thúc đúng hợp đồng cũ một lần. Hồ sơ đã qua hết bài luôn có mục tiêu tái thử |
| P0 | XP chia sai hoặc người chơi qua hết nội dung trước cột mốc tiếp theo | Xác minh mọi mốc có đường kiếm đủ XP, điểm hệ, tinh thạch và Drops từ nội dung đã mở. Kiểm tra cả hồ sơ vừa hết nắng và hồ sơ không xem quảng cáo. Tách số lần chơi, số đơn vị luyện và tiến độ campaign. Giới hạn lịch sử thưởng theo mã bài, phiên bản thử thách và thời gian hiện hành để tránh phình save |
| P0 | [Đường kiểm thử SlimePilot](../../../Studies/PetLife/Assets/World/SlimePilot.cs#L13) dùng 95% lực ở S6 và S4, 100% ở S11 và S18. Đây là lời giải mẫu, chưa chứng minh mức lực tối thiểu | Dùng chung hàm tính tốc độ cho đường ngắm, nhả tay, [gợi ý](../../../Studies/PetLife/Assets/LifeGlassLesson.cs#L26) và phát lại. Giữ vùng kéo cũ, kể cả khi ngón tay ra xa. Đo nhiều điểm quanh góc và lực mẫu. Nếu mức tối thiểu chỉ thắng bằng một cú hoàn hảo, nới bệ hoặc chỉnh vị trí |
| P0 | [Mạch kính](../../../Studies/PetLife/Assets/GlassCircuit.cs#L20) cần ít nhất hai tiếp điểm đúng hướng, đi theo thứ tự. [Kết thúc](../../../Studies/PetLife/Assets/LifeTrain.cs#L143) kiểm đủ 32 hạt | Không cho tăng lực bỏ qua công tắc. Nhánh biến hình có cờ mở cửa phụ riêng, hai nhánh hợp lại trước điều kiện thắng. Kiểm tra không mất hạt, không trùng hạt, không tự bám lại ngay sau tuột và mọi điểm rơi có cách quay lại |
| P1 | Slime được dựng từ [nguồn ghim](../../../Tools/build-abyss-play.py#L18) và [bước dựng Pet Life](../../../Tools/build-pet-life.py#L38). Sửa file trong Artifacts sẽ mất sau khi dựng lại | Đưa phần mở rộng vào nguồn Pet Life và bước dựng có kiểm tra phiên bản. Giữ riêng [luật Spatial](../../../Docs/COGHE_LEVEL_DESIGN_RULES.md#L21). Hình thái và đồ trang trí không thay collider. Cùng chỉ số, mọi hình thái cho cùng kết quả với cùng chuỗi điều khiển |
| P1 | Mô phỏng chất lỏng, dùng hiệu ứng trên từng hạt và thêm timer có thể gây giật trên di động | Tái sử dụng tiếp điểm đã có. Tính sức bám và sức chịu đựng theo bước mô phỏng. Chỉ một thanh khí, một vùng kiểm tra và hiệu ứng dùng lại. Dừng khi ứng dụng vào nền. Đo p95, p99 thời gian khung và GC trên iPhone và OPPO với E0, E3, E9. So cùng cảnh, cùng máy trước và sau |

## 8. Thứ tự thử và quyết định tiếp theo

1. **Thử vòng chơi ngắn.** C1–C5, một màn cần quay lại sau chăm, hai trò Linh hoạt mới, một bài nhập môn miễn phí cho từng hệ. Cho qua E1 và E2 bằng bốn lựa chọn khác nhau. Thử cả học trước và chơi C4 trước. Giữ thời gian mục tiêu 5 và 10 phút, đo trung vị và nhóm chậm. Ghi rõ lần người chơi mất phương hướng.
2. **Thử quyền lựa chọn.** Một màn có hai lời giải, đường chuẩn vẫn đủ hấp dẫn với điểm thấp. Cho người chơi thử cùng phòng lần hai sau khi luyện một môn. Hỏi họ điều gì vừa thay đổi trước khi giải thích. Nếu họ chỉ thấy con số tăng, cần sửa phản hồi và bố trí phòng.
3. **Thử độ bền nội dung.** Đo số phòng và biến thể thật người chơi chọn, số lần lặp liên tục, thời gian chờ, tỷ lệ quay lại đúng màn sau chăm, tỷ lệ tự chọn chơi thêm mini game, tỷ lệ người chỉ muốn đi campaign. Thử số lượng bài đủ chơi nhiều buổi trước khi đặt cổng thắng bắt buộc mỗi lần tiến hoá.
4. **Chỉ mở rộng khi qua kiểm chứng.** Mỗi phòng cần đường giải ở chỉ số tối thiểu, thử mức giữa, từng hệ tối đa và toàn bộ tối đa. 30 và 60 FPS, E0 và E9, màn hẹp và rộng. Thử trượt tay, ngắm lâu, đi sai đường, nhảy thẳng tới đích, rời ứng dụng, tải lại, bấm nhận liên tục và hết năng lượng đúng lúc. Phải có cách quay lại từ mọi nhánh. Mỗi màn thực hiện sau này dùng [hồ sơ chuẩn](../../../Docs/LevelDesign/COghe/LEVEL_TEMPLATE.md) và bổ sung bài thử vào [PetPlayer](../../../Tools/Tests/PetPlayer.sh#L55).
5. **Đánh giá bằng hành vi thật.** So bản hiện tại và bản thử với nhóm chơi tương đương. Theo dõi thời gian tới E1/E2, tỷ lệ tự quay lại campaign sau luyện, số môn tự chọn và độ phân tán của 12 dòng. Đánh giá D1/D7 khi đủ dữ liệu. Ban đầu dùng quan sát và nhật ký QA cục bộ, giữ nguyên quyền riêng tư và giới hạn trẻ em.

### Bằng chứng và cách chạy lại

Đã chạy sáu bộ thử hiện hành, đều qua. PetGlassIntro có 9.104 phép kiểm tra, PetDays có 555, PetLife có 191.669, PetCareHistory có 359, PetStarRoutes kiểm 154 bố trí từ hai nhật ký bay. PetTrainingEconomy cho kết quả nền E9 ngày 65 khi chơi bốn lượt thắng mỗi ngày và ngủ mỗi tối. Các phép kiểm tra này không thay cho chơi thử các cơ chế được đề xuất.

Chạy tại thư mục gốc với Python 3, Mono và csc. Bài mô phỏng dùng thư mục tạm riêng và không ghi hồ sơ chơi.

```sh
for suite in PetGlassIntro PetDays PetTrainingEconomy PetLife PetStarRoutes PetCareHistory
do
  sh "Tools/Tests/$suite.sh" || exit 1
done
python3 PLANS/pet-life/campaign-review/probe.py > /tmp/coghe-campaign-results.csv
diff -u PLANS/pet-life/campaign-review/results.csv /tmp/coghe-campaign-results.csv
```

Dấu vân tay SHA-256 rút gọn của bản được đo gồm PetLifeModel `0e3fa17d839e4b02`, PetState `f7b4f4dacac40780`, PetArchive `8bf52b60db5f7627`, PetTrainingEconomy `b3e7b8e0b89433bf` và Lineage `342f51b6219cb083`.
