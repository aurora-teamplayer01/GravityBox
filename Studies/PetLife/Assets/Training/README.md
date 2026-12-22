# COghe Pet Life · Campaign và luyện tập

## 1. Phạm vi và ý đồ

[GDD](../../../../PLANS/COGHE_PET_LIFE_GDD.md) · Tư liệu ngày 17/12/2026, trước khi tách Campaign, gồm [hình và video Unity](../../../../Docs/Verification/COghePetLife/OrbitTraining/review.html) và [nhật ký](../../../../Docs/Verification/COghePetLife/OrbitTraining/checks.txt).

**Chăm sóc → luyện tập → vượt Campaign → lên cấp → tiến hoá.** Trên Home, chọn **Campaign** để kiếm XP hoặc **Train** để rèn bốn chỉ số, kiếm Drops và tinh thạch. Mỗi lần tiến hoá cần cả trạng thái tốt, đủ XP, ngày nuôi, chỉ số và tài nguyên theo [PetLifeModel](../Model/PetLifeModel.cs).

| Chế độ | Nội dung | Lưu tiến độ |
|---|---|---|
| Campaign | 20 phòng kính, cùng thao tác kéo ngược rồi thả | Giữ mã cũ 1/0–1/9 và thêm 1/10–1/19 trong [v12](../Model/README.md). Mỗi màn có hạng riêng |
| Train → Mini games → Power gym, Puzzle lab, Race track | 21 bài Sức mạnh, Sáng tạo, Sức bền | Ba nhóm 7 bài, mỗi bài có hạng riêng |
| Train → Mini games | 9 trò × 4 thử thách, gồm 4 trò gốc và 5 trò Linh hoạt mới | Lưu số lần thắng và điểm cao từng thử thách |

Hồ sơ chung theo [mẫu thiết kế](../../../../Docs/LevelDesign/COghe/LEVEL_TEMPLATE.md). Mã lưu môn/bài bắt đầu từ 0. Trong game đếm từ 1. Ký hiệu C01–C20 chỉ vị trí trên bản đồ, còn S1, S5… là mã cảnh kính. Sau bài làm quen, tăng số quyết định về hướng, vị trí, trí nhớ hoặc nhịp rồi kết hợp các kỹ năng.

## 2. Thứ tự, cơ quan và đường giải

### Campaign · thoát khỏi 20 phòng kính

Vượt từng màn theo thứ tự. Ba màn đầu nằm trong phần mở đầu ngay sau intro. Từ C04 cần Lv3 và đạt mốc tiến hoá ghi trong bảng. Cột điểm là **tổng** Sức mạnh, Linh hoạt, Sáng tạo và Sức bền. Qua màn giữ nguyên điểm đã tập. Cách vào màn, phí và XP ở mục 7.

| Màn | ID | Tên | Mốc và tổng điểm | Bố trí và hướng chơi ở hạng 1 |
|---|---|---|---|---|
| C01 | 1/0 | Glass House · S1 | Mở đầu | 2 lượt. Đáp lên nút vàng trên sàn. Khi cửa mở, bật qua lỗ sáng. |
| C02 | 1/1 | Narrow Passage · S5 | Mở đầu | 4–5 lượt. Kéo chếch lên trái để chúi xuống khe đầu, bám lại, bật lên bậc và luồn qua khe cuối. Giữ nguyên ba khe, không thêm nút. |
| C03 | 1/2 | Spring Room · S6 | Mở đầu | 6 lượt. Qua đệm xanh tới vách phải, bật lên trần rồi đáp xuống bệ. Vòng qua mép bệ tới nút ở vách dưới, chạm nút sàn và trượt sang trái. |
| C04 | 1/3 | Bank & Slide · S13 | E1 | 7 lượt nếu qua khe ngay. Từ vách trái qua dãy bệ cao thấp rồi rơi xuống sàn. Canh lực để trượt dưới vách. |
| C05 | 1/4 | Glass Well · S4 | E2, 15 điểm | 8 lượt. Từ nút dưới đáy, bật chéo qua lại giữa hai vách giếng tới nút trên trần. |
| C06 | 1/5 | Tailwind · S11 | E2, 25 điểm | 9 lượt. Từ vách trái lên trần rồi xuống sàn. Đáp lên bậc kính, bật quạt và dùng gió ngang sang vách đối diện. Nút 7 hạ 30 mm để cách miệng cửa 68 mm. |
| C07 | 1/6 | Updraft · S18 | E2, 25 điểm | 10 lượt. Đổi tầng giữa sàn và các bệ thấp, đón luồng gió đi lên rồi trở về hốc bên trái. |
| C08 | 1/7 | Twin Spires · S16 | E2, 30 điểm | Bật lên các gờ bên phải, trở xuống đáy rồi đổi sang các bệ so le bên trái cột nảy. |
| C09 | 1/8 | Cargo Climb · S17 | E2, 30 điểm | Đáp vào vùng sáng trên vách và sàn để thông khe. Luồn dưới vách, leo bên phải, bật vào thùng để đẩy sang trái rồi vòng lên vách đối diện. |
| C10 | 1/9 | Reactor Run · S20 | E2, 30 điểm | Bật từ vách trái sang bệ thấp, trở lại vách rồi lên bệ cao và quay xuống nút sàn. Qua khe, đẩy thùng vào cảm biến và phối hợp đệm nảy với gió nâng tới cửa cao. |
| C11 | 1/10 | [Last Grip · S111](../../../../Docs/LevelDesign/COghe/PetFlood/C11/README.md) | E2, 30 điểm | 16 cú trong đường thử. Bám dải hổ phách hai lần ở chân vách, rơi có chủ đích xuống nút đáy rồi leo đổi phía qua hẻm đến cửa. |
| C12 | 1/11 | [Switch Sides · S112](../../../../Docs/LevelDesign/COghe/PetFlood/C12/README.md) | E2, 30 điểm | 17 cú trong đường thử. Bật lùi gọi dải bám hạ xuống, leo ở vách phải, vượt nhánh thấp rồi bật khỏi dải trái lên chốt cuối. |
| C13 | 1/12 | [Crane Lift · S113](../../../../Docs/LevelDesign/COghe/PetFlood/C13/README.md) | E2, 30 điểm | 18 cú trong đường thử. Nhấn đối trọng cho thang bên kia nhô lên, đi vòng qua bậc cao rồi đổi sang hai thang độc lập. |
| C14 | 1/13 | [Rail Hop · S114](../../../../Docs/LevelDesign/COghe/PetFlood/C14/README.md) | E2, 30 điểm | 19 cú trong đường thử. Gọi toa ở vách phải, luồn dưới vách chắn rồi đổi sang thang đứng. Bật lên tay đòn để vượt trụ trước khi leo vách trái. |
| C15 | 1/14 | [Reverse Rail · S115](../../../../Docs/LevelDesign/COghe/PetFlood/C15/README.md) | E2, 30 điểm | 20 cú trong đường thử. Nhấn đối trọng, kích đảo chiều trên cao, đón lại chính toa đó rồi nối chuyến qua thang, bè thấp và bè cao. |
| C16 | 1/15 | [Air Pocket · S116](../../../../Docs/LevelDesign/COghe/PetFlood/C16/README.md) | E3, 50 điểm | 21 cú trong đường thử. Lặn mở dòng nâng, lấy hơi trên phao, vượt bậc khô rồi trở xuống bể thứ hai trước cú bật lên cột nước. |
| C17 | 1/16 | [Deep Dive · S117](../../../../Docs/LevelDesign/COghe/PetFlood/C17/README.md) | E3, 50 điểm | 22 cú trong đường thử. Lặn dưới vách, bật qua dòng ngược, mượn dòng xiên để ngoi lên rồi quay xuống bể thứ hai bám tường ướt. |
| C18 | 1/17 | [Float Ferry · S118](../../../../Docs/LevelDesign/COghe/PetFlood/C18/README.md) | E3, 50 điểm | 23 cú trong đường thử. Cởi neo, điều phao ngang, đón lượt về rồi lên vách để mở chuyến dài. Lặn qua vách thứ hai, đổi thang và leo dọc bể. |
| C19 | 1/18 | [Siphon · S119](../../../../Docs/LevelDesign/COghe/PetFlood/C19/README.md) | E3, 50 điểm | 24 cú trong đường thử. Bật khỏi vách xuống xi phông, bám kiện hàng theo dòng xuôi, rồi vượt dòng ngược ở cửa hút trước khi gọi thang cuối. |
| C20 | 1/19 | [High Tide · S120](../../../../Docs/LevelDesign/COghe/PetFlood/C20/README.md) | E3, 50 điểm | 26 cú trong đường thử. Mở van đáy, cân hai phao, đi qua bể ngược dòng và kiện hàng, leo ngược về van cao. Cưỡi phao nổi theo thủy triều để bật qua cửa mái. |

### Training · Mini games

Từ Home, bấm **Train** để mở thẳng **Mini games**. Danh sách hai cột cuộn dọc, có thanh báo vị trí. Chạm thẻ để mở đúng trò hoặc nhóm bài. Vuốt dọc, đổi hướng, thả ngoài thẻ hay gián đoạn chạm đều không bắt đầu bài hoặc trừ năng lượng. Quay lại từ bài tập sẽ giữ vị trí vừa xem. Phòng kính nằm ở **Campaign** trên Home.

Từ E1, bốn trò gốc, [năm trò phản xạ](Agility.md) và ba nhóm bài cùng nằm trong danh sách này. Candy Vault có thẻ riêng. Ba nhóm bài được đưa lên đầu cho hồ sơ E0 cũ. Thẻ bị khóa cho biết mốc tiến hoá cần đạt. Chế độ thử riêng `-pet-training-preview` vẫn giữ bốn lối vào để thử các bài tập và phòng kính.

Mỗi trò trong bảng sau có bốn thử thách. Muốn lên thử thách kế tiếp phải nhận thưởng thử thách trước trong cùng trò và đạt hình thái yêu cầu. Các cột ghi lần lượt bốn mốc tiến hoá và số mục tiêu thành công. Một mục tiêu có thể cần nhiều động tác.

| Trò | Chỉ số | Mốc | Mục tiêu | Điều khiển và biến thể |
|---|---|---|---|---|
| [Smash Lab](../Arcade/SmashLab.cs) | Sức mạnh | E1/E2/E3/E4 | 3/5/6/9 chồng | Chọn cột, kéo xuống nén cơ thể rồi thả để phá băng. Tận dụng sóng xung kích, tăng lực và phá giáp. |
| [Candy Vault](../Arcade/CandyVault.cs) | Linh hoạt | E1/E2/E3/E4 | 2/4/6/8 viên kẹo | Kéo ngược và thả để bật tới kẹo. Đổi hướng qua trống nảy, đón đầu mục tiêu di động rồi phối hợp hai trống. |
| [Living Bridge](../Arcade/LivingBridge.cs) | Sáng tạo | E1/E2/E3/E4 | 2/3/4/5 cầu | Kéo giãn COghe nối các điểm. Uốn đường qua sao, tránh gai và tìm lối qua mê cung. |
| [Bubble Dive](../Arcade/BubbleDive.cs) | Sức bền | E1/E2/E3/E4 | 4/7/11/16 bong bóng | Rê ngang để bơi, giữ để thu mình qua khe. Bù dòng nước khi đi qua nhiều cửa liên tiếp. |
| [Achoo!](../Arcade/Achoo.cs) | Linh hoạt | E1/E2/E3/E4 | 3/5/7/9 lần bật | Nhấn giữ cho COghe ép dẹt né gió. Thả khi đèn xanh. Sau đó có hai luồng liên tiếp và khoảng thả ngắn hơn. |
| [Snack Snap](../Arcade/SnackSnap.cs) | Linh hoạt | E1/E2/E3/E4 | 3/5/7/9 món | Chạm món ăn sáng lên trong tầm lưỡi. Khi hai món cắt nhau, chọn món trùng mẫu ở trên. |
| [Tentacle Beat](../Arcade/TentacleBeat.cs) | Linh hoạt | E2/E2/E3/E4 | 3/5/7/9 nhịp | Vuốt theo mũi tên sáng để xúc tu đánh nhịp. Đổi bên, chờ phách nghỉ, theo tốc độ thay đổi. |
| [Jelly Juggle](../Arcade/JellyJuggle.cs) | Linh hoạt | E3/E3/E3/E4 | 3/5/7/9 lần đỡ | Trượt ngang đỡ bóng rơi, đọc đường cong. Ở thử thách cuối, căn điểm tiếp xúc để bóng nảy vào chuông. |
| [Freeze Flash](../Arcade/FreezeFlash.cs) | Linh hoạt | E4/E4/E4/E4 | 3/5/7/9 kiểu ảnh | Chạm khi đèn ống kính chuyển xanh để đứng tạo dáng. Nếu quá sớm, chạm lại để nhảy múa rồi bắt nhịp mới. |

### Mini games · Power gym, Puzzle lab, Race track

Ba bảng dưới dùng mốc **Lv**. Từ E2, bài thứ hai của mỗi môn mở từ Lv3 thay vì Lv6. Từng bài vẫn cần hoàn thành các bài trước cùng môn.

Mỗi cột hạng đếm thao tác đúng của đường giải mẫu. Một nhát kéo và thả, một lần chạm thẻ hay một lần xoay ống tính một thao tác. Số này tăng qua từng bài cùng hạng và qua từng hạng cùng bài. Độ khó cảm nhận còn phụ thuộc vào trí nhớ, nhịp và độ chính xác.

#### Sức mạnh · đẩy, nâng, kéo và hãm

[Cơ chế tải](CorePress.cs) mô phỏng sức căng giữa tay và vật. Lõi lăn theo chiều dài mặt dốc. Thả tạ hoặc đối trọng khi chưa đủ lực sẽ làm vật rơi xuống và nảy nhẹ khi chạm chặn. Tốc độ kéo ảnh hưởng đến quãng trôi thêm lúc buông, tối đa sáu đơn vị trên khung rộng 390. Hạt sáng báo điểm dừng dự kiến. Từ hạng 3, một, hai rồi ba trạm cuối yêu cầu hãm trong vòng bạc hà, kể cả ở các bài đầu.

| ID | Tên | Mốc | Số thao tác từ hạng 1 → 5 | Mục tiêu ở hạng 1 |
|---|---|---|---|---|
| 0/0 | Core Push | 2 | 3 / 4 / 5 / 6 / 7 | Đẩy lõi sang phải, thả khi qua vạch. |
| 0/1 | Switchback | 6 | 4 / 5 / 6 / 7 / 8 | Đổi phía đẩy phải, trái, phải, trái. |
| 0/2 | Barbell Lift | 11 | 5 / 6 / 7 / 8 / 9 | Nâng thanh tạ ba lần, xen hai lần đẩy ngang trái chiều nhau. |
| 0/3 | Pulley Press | 17 | 6 / 7 / 8 / 9 / 10 | Kéo dây xuống, nâng, đẩy phải. Kéo dây, đẩy trái rồi nâng. |
| 0/4 | Hill Freight | 25 | 7 / 8 / 9 / 10 / 11 | Theo dốc chéo hai phía, kết hợp tời, nâng và đẩy. |
| 0/5 | Dock Control | 34 | 8 / 9 / 10 / 11 / 12 | Những trạm có vòng yêu cầu hãm lực, đi quá thì kéo lùi trước khi thả. |
| 0/6 | Power Circuit | 44 | 9 / 10 / 11 / 12 / 13 | Phối hợp sáu hướng. Phải hãm đúng khoảng ở mọi trạm. |

#### Sáng tạo · nhận dạng, suy luận và nối đường

[Bộ câu đố](InkShapes.cs) thêm quy tắc gương từ hạng 3. Hai mũi tên hướng vào đường vàng yêu cầu tìm hình đối xứng. Hai mũi tên cùng chiều yêu cầu lặp dãy. Thẻ nhớ mở rộng đến bảy cặp trên ba hàng. Một khúc cua hoặc ngã rẽ ở bảng ống hạng 3 trở lên nằm ngược hướng, cần hai lần xoay để khớp.

| ID | Tên | Mốc | Số thao tác từ hạng 1 → 5 | Mục tiêu ở hạng 1 |
|---|---|---|---|---|
| 2/0 | Shadow Match | 2 | 3 / 4 / 5 / 6 / 7 | Chạm hình trùng bóng hoặc kéo nó vào khuôn. |
| 2/1 | Missing Beat | 6 | 4 / 5 / 6 / 7 / 8 | So hai nửa dãy lặp để tìm dấu bị khuyết. |
| 2/2 | Memory Lab | 11 | 6 / 8 / 10 / 12 / 14 | Ghi nhớ trước khi chạm, mở ba cặp giống nhau. Cặp đúng giữ nguyên. |
| 2/3 | Echo Code | 17 | 7 / 9 / 11 / 13 / 15 | Nhớ và chạm lại chuỗi. Chạm mã để xem lại khi cần. |
| 2/4 | Ink Pipes | 25 | 9 / 11 / 13 / 15 / 17 | Mỗi chạm xoay một phần tư vòng. Dẫn mực từ giọt đến sao. |
| 2/5 | Twin Pipes | 34 | 12 / 14 / 16 / 18 / 20 | Tìm chỗ rẽ nhánh để cả hai sao cùng sáng. |
| 2/6 | Lab Remix | 44 | 17 / 21 / 25 / 29 / 33 | Tìm hình, ghép đôi, nhớ mã và giải hai bảng ống liên tiếp. |

#### Sức bền · giữ nhịp

[Đường chạy](TrackRun.cs) dùng quỹ đạo parabol và nén chân khi tiếp đất. Rào giữ nguyên vị trí lúc chạm, trôi qua khi bé ở trên không. Chạm đúng phím khi ngôi sao ở giữa vạch vàng ba lần liên tiếp để thắp sáng ba sao nhỏ. Chạm trong dải xanh vẫn qua bước nhưng ngắt chuỗi chuẩn. Ba sao ở đây chỉ phản hồi nhịp, không thay đổi phần thưởng.

| ID | Tên | Mốc | Số thao tác từ hạng 1 → 5 | Mục tiêu ở hạng 1 |
|---|---|---|---|---|
| 3/0 | Track Steps | 2 | 4 / 5 / 6 / 7 / 8 | Chạm Step lúc sao ở trong dải sáng. |
| 3/1 | Twin Tracks | 6 | 5 / 6 / 7 / 8 / 9 | Luân phiên chân trái và phải theo nhịp. |
| 3/2 | Pace Change | 11 | 6 / 7 / 8 / 9 / 10 | Đọc khoảng cách mới giữa hai nhịp trước khi đổi chân. |
| 3/3 | Hurdle Run | 17 | 7 / 8 / 9 / 10 / 11 | Nhảy qua rào ở nhịp ba và sáu. |
| 3/4 | Low Clearance | 25 | 8 / 9 / 10 / 11 / 12 | Nhảy qua rào rồi cúi tránh thanh cao. |
| 3/5 | Hill Climb | 34 | 9 / 10 / 11 / 12 / 13 | Bước cùng bên hai lần, qua dốc tăng tốc và cúi tránh. |
| 3/6 | Lab Marathon | 44 | 10 / 11 / 12 / 13 / 14 | Nhảy đôi, cúi, đổi chân và lên dốc trong một đường chạy. |

## 3. Không gian và luật tiếp xúc

Phòng tập dùng khung dọc 390 × 844 chính diện. Dành vùng đầu cho tạm dừng và thử lại. [GlassHouse](../World/GlassHouse.cs) lấy bệ, gió và cửa từ cảnh chơi. COghe bám được trên kính trần. Vật liệu tím trượt, đệm xanh lục nảy, xanh lam là gió. [GlassLayout](../Editor/GlassLayout.cs) chỉ bổ sung cơ quan vào các bản sao trong Pet Life. Giữ nguyên cảnh nguồn và thứ tự S1 → S5 → S6 → S13 → S4 → S11 → S18 → S16 → S17 → S20.

**Một cách điều khiển cho cả hai mươi phòng và mọi phòng sau.** Khi bé đã bám, đặt ngón tay ở bất cứ đâu trong vùng chơi, kéo ngược hướng muốn bật và thả. Xem đường chấm và phần trăm lực khi kéo. Mỗi lần thả tạo một cú bật liên tục. Từ đó trọng lực, gió, độ nảy và các mặt kính quyết định quỹ đạo cho tới lần bám tiếp theo. Không có bước dừng giữa không trung.

**Linh hoạt và lực bật.** Từ C04 tới C20, nếu tiếp tục kéo quá mốc 100%, [Linh hoạt](../Model/PetCampaignTrial.cs) nâng trần tốc độ lúc thả từ +0% ở 2 điểm lên +5% ở 26 điểm, tăng tuyến tính và dừng ở đó. Phần tăng thêm phụ thuộc độ kéo vượt mốc. Mọi cú kéo trong khoảng cũ giữ nguyên lực, kể cả ở Linh hoạt cao. Ba phòng mở đầu dùng lực chuẩn ở mọi mức Linh hoạt. Dải hổ phách mới có thời gian bám theo Sức mạnh và phòng ngập có thời gian lặn theo Sức bền. Kính thường vẫn bám được.

**Nút nhấn và cửa.** [GlassCircuit](../GlassCircuit.cs) chỉ nhận nút vàng hiện tại khi ít nhất hai hạt của bé tì vào đúng mặt nút. Các nút ở lượt sau còn mờ. Nút vừa nhấn lún xuống, chuyển xanh ngọc và hiện dấu ✓. Thân bé có thể tì lên nút khi đang trượt rồi đi tiếp ngay. Nút cuối mở hai cánh cửa chắn lỗ. Vượt qua một nút chưa sáng hoặc bật hụt thì quay lại từ vị trí vừa đáp, các nút đã nhấn vẫn sáng. Mặt trên bậc kính mới cho bám, các cạnh và mặt dưới trơn.

**Khung nhìn.** [GlassFollow](../World/GlassFollow.cs) di chuyển theo COghe theo cả hai trục, giữ nguyên góc chính diện. Camera đứng yên lúc kéo và tạm dừng, theo đà bay sau khi thả, chuyển về lỗ khi bé bắt đầu thoát. Giảm chuyển động bỏ phần đón trước hướng bay. [Mũi tên vàng](../World/GlassCircuitArt.cs) chỉ nút kế tiếp ngay cả khi nằm ngoài khung. Khi mở cửa, hướng dẫn ưu tiên sao còn thiếu rồi mới đến lối ra.

**Cơ quan tự kích hoạt.** Vị trí đáp và lực va chạm quyết định đường đi. Trong C09 và C10, thùng trên ray nhận lực từ thân COghe. Cảm biến phát sáng khi thùng tới đích. Chỉ thay bố trí, cơ quan và cách phối hợp chúng. Không thêm thanh kéo ngang, nút kỹ năng, chạm trực tiếp vào thùng hay thao tác bấm đúng lúc giữa chuyến bay.

## 4. Hoàn thành và phục hồi

- Trong Train → Sức mạnh, kéo thùng hoặc thanh tạ trực tiếp hoặc dùng ô điều khiển phía dưới. Kiểm tra độ dài, độ lệch, điểm hãm khi nhả. Không tính một lần giữ thành nhiều nhát.
- Đường chạy nhận một lần chạm mới mỗi bước. Nhịp hụt lặp lại, giữ các bước đã xong.
- Bảng trí nhớ cho xem trước tới khi bắt đầu. Mã sai giữ phần đúng. Ống xoay thêm một vòng được. Không giới hạn thời gian giải.
- Phòng kính yêu cầu mở cửa nếu có và đủ 32 hạt ra ngoài. Có ba sao từ lượt đầu. Sao là mục tiêu phụ. Retry đặt lại nút, cửa, camera và sao, giữ phí đã trả. Ba phòng mở đầu chỉ trừ chỉ số một lần khi thoát thành công. Lần xem trước S13 trong hướng dẫn báo đói trước khi tính phí.
- Tạm dừng huỷ động tác dở. Retry làm lại bài trong cùng lượt. Sau hai lần sai liên tiếp, các bài tập canh lực và nhịp cho thêm dung sai.

## 5. Luồng dữ liệu

[LifeCampaign](../LifeCampaign.cs) điều phối bản đồ và nhận XP tự động khi thắng. [LifeTrain](../LifeTrain.cs) quản lý vào phòng, trả phí và kết quả. [LifeTrainingShelf](../Arcade/LifeTrainingShelf.cs) điều phối thẻ trò chơi, thao tác vuốt và mở bài khi nhả tay. [LifeAgility](../Arcade/LifeAgility.cs) giữ lối tắt từ hướng dẫn Linh hoạt, [AgilityArcades](../Arcade/AgilityArcades.cs) chọn luật chơi và [PetArcade](../Arcade/PetArcade.cs) xử lý vòng chơi. [PetExercise](PetExercise.cs) điều phối [tải](CorePress.cs), [câu đố](InkShapes.cs) và [đường chạy](TrackRun.cs). [PetLifeModel](../Model/PetLifeModel.cs) ghi nhận bài đã qua và số lượt thắng của từng mã. Pose, số vây, gạc hoặc đuôi không đổi lực và vùng trúng. Sự thay đổi chỉ thuộc Pet Life.

## 6. Đọc hình

Trong Train, hướng đẩy thể hiện trên cả cơ quan và vùng ngón cái. Nhịp dùng biểu tượng chân, nhảy, cúi và ngôi sao chạy qua dải. Mỗi hình ghép có đường nét riêng. Mạch nối sáng dần từ nguồn. Thú đặt dưới bảng câu đố. Giữ hình dáng thân, mắt, phản ứng trước khi bật, vui khi đúng và hụt hẫng khi trượt. Các bề mặt dùng chung lớp vẽ [PetExerciseArt](PetExerciseArt.cs).

## 7. Độ khó và kinh tế

So số động tác giữa các bài **cùng hạng**. Các số trong bảng là đường giải tham khảo. Mỗi lần kéo thả tạo lực tính một thao tác. Bé tì vào nút, nảy qua đệm hay trượt qua cửa trong cùng cú bật đều không tính thêm. Người chơi có thể tìm đường ngắn hơn. Hai bài cùng số lần kéo vẫn đòi hỏi kỹ năng khác nhau, chẳng hạn Glass Well cần liên tục đổi vách trong lúc leo cao. Không tính những lần kéo sai chủ đích của bài test.

Mỗi màn Campaign và mỗi bài trong ba nhóm luyện tập có 5 hạng riêng. Mix xoay đề ở hạng 5. Mỗi phòng có ba sao, đổi vị trí theo hạng và xoay qua tám bộ khi chơi lại. Các bài khác đổi hướng tải, nhịp, dung sai, bố trí ký hiệu, số cặp và độ dài mã. Ở hạng 5, đường giải Sáng tạo cần 7, 8, 14, 15, 17, 20, 33 thao tác.

### Giai đoạn làm quen của hồ sơ mới

1. C01–C03 cộng **8 XP mỗi màn**, mỗi lần qua màn trừ 7 No, 1 Sạch và 2 Năng lượng. Tổng ba phòng là 24 XP, tiêu 21 No, 3 Sạch và 6 Năng lượng.
2. Sau khi COghe từ chối bật ở C04, cho ăn táo, tắm và chơi bóng. Ba lần chăm cộng tổng cộng 6 XP để đạt 30 XP. Khi chơi bóng xong, nhận một lần gói khởi đầu gồm 5 Drops, 1 tinh thạch, bốn chỉ số 1/2/1/1 và 1 đơn vị tập. Chăm đủ rồi tiến hoá E1.
3. Sau E1 cần **qua C04 và thắng một lượt tập**, theo thứ tự nào cũng được. C04 tự cộng 20 XP và có lối sang Train nếu chưa tập. Lượt tập đầu ở E1 tính hai đơn vị, thêm 10 điểm chỉ số, 10 Drops và 2 tinh thạch. Khi đủ 50 XP, 15 điểm tập và cả bốn chỉ số chăm sóc đều từ 60, dùng 6 Drops và 2 tinh thạch để lên E2.
4. Từ E2 đến E8, mỗi giai đoạn cần thắng ít nhất một màn Campaign **có XP** để tiến hoá tiếp. Vẫn cần ngày nuôi, XP, điểm tập từng môn, tổng điểm, số đơn vị tập mới và chi phí theo mốc.

### Lượt chơi thường

- **Điều kiện.** COghe đang thức, hết kiệt sức, No từ 25 và Năng lượng từ 6. Train cần tối thiểu Lv2. Mỗi lượt bắt đầu trừ 4 No, tối đa 3 Sạch, 6 Năng lượng một lần. Retry giữ cùng lượt đã trả phí. Bỏ lượt đã bắt đầu mất phí. Chế độ thử `PracticeOnly` tách khỏi hồ sơ thật.
- **Campaign.** Lần thắng đầu mỗi màn C04–C20 cộng 20 XP. Thắng đủ ba sao nhận thêm 3 Drops ngoài chế độ PracticeOnly. Thắng Campaign giữ nguyên điểm tập và tinh thạch. Trước khi xong C10, chơi lại vẫn lên hạng. Sau C10, mục tiêu luân phiên tiến thêm ba vị trí trong mười phòng đầu. Sau C20, vòng ôn gồm cả hai chương. Thưởng chính 20 XP tối đa một lần mỗi 24 giờ, còn lại 8 XP. Có một lựa chọn dễ trong C01–C03 trị giá 8 XP. Các màn khác vẫn chơi được với 0 XP. Pause → Play original giữ hạng và không nhận XP mục tiêu chính. Lựa chọn dễ vẫn được 8 XP.
- **Train.** Mỗi đơn vị tập cho 4 điểm môn chính, 1 điểm bổ trợ, 5 Drops và 1 tinh thạch trước E9. Khi nhận nhiều đơn vị, điểm bổ trợ đầu theo cặp hoặc lựa chọn, các điểm sau vào môn yếu nhất ngoài môn chính. Lượt thường tính một đơn vị. Từ E2, lượt thắng đầu khi đủ 24 giờ từ lần thưởng ba trước đó tính ba đơn vị. Mỗi lượt thắng từ E2 còn được 2 XP tối đa bốn lần trong 24 giờ, độc lập số đơn vị. Pause → Play original trong ba nhóm bài giữ hạng và phần thưởng tập.
- **Chăm sóc.** Mỗi 30 điểm thực hồi cho một nhu cầu đem lại 2 XP, tối đa hai lần mỗi nhu cầu trong 24 giờ. Ngủ sang ngày làm mới lượt phơi nắng. Các mốc thưởng theo giờ vẫn đếm thời gian thực. Xem [thử năng lượng, phơi nắng và ngủ sang ngày](../../../../Docs/Verification/COghePetLife/PetDays/README.md).

## 8. Kiểm chứng

Chạy từ gốc dự án. Hai lệnh đầu dùng Mono, các lượt sau dùng bản Unity macOS riêng với đầu vào mô phỏng và dữ liệu thử. Xem ảnh và nhật ký trong `Artifacts/PetLifeRuns`.

```sh
sh Tools/Tests/PetCampaign.sh
sh Tools/Tests/PetGestures.sh
python3 Tools/build-pet-life.py
bash Tools/Tests/PetPlayer.sh intro
bash Tools/Tests/PetPlayer.sh intro-tablet
bash Tools/Tests/PetPlayer.sh campaign
bash Tools/Tests/PetPlayer.sh agility
bash Tools/Tests/PetPlayer.sh agility-tablet
bash Tools/Tests/PetPlayer.sh mini-games
bash Tools/Tests/PetPlayer.sh lessons
bash Tools/Tests/PetPlayer.sh ranks
bash Tools/Tests/PetPlayer.sh adult-slime
```

- `PetCampaign.sh` kiểm tra mở khoá, phí, thưởng, dữ liệu cũ và tiến độ đến E10. `PetGestures.sh` thử 21 bài của ba nhóm với 1.512 lượt ở 15, 30, 60, 120 Hz, cả đường giải trực tiếp lẫn thao tác lạc hướng và huỷ. [Kiểm thử động tác](PetExerciseProof.cs) đo riêng gia tốc thả tạ và nhảy rào theo tọa độ màn hình, với 240 đơn vị ứng với 1 m và sai số cho phép 0,04 m/s² quanh 9,81 m/s². Bài thử còn kiểm tra khoảng hở khi vượt rào, tiếp đất và chuỗi ba nhịp chuẩn.
- `intro` và `intro-tablet` kiểm tra mở đầu tới E2. `campaign` dùng [SlimePilot](../World/SlimePilot.cs) thử cùng thao tác kéo ngược rồi thả trong 20 phòng, kể cả khi chuyển từ C07 sang C08. Có cấp sẵn điều kiện giữa các phòng để tách kiểm tra đường giải khỏi thời gian nuôi.
- `campaign-controls` thử riêng C08–20 ở 60 và 30 Hz. Kích hoạt nút đầu tiên rồi bấm thử lại, kiểm tra mạch được đặt lại, cùng một lượt trả phí và đủ 32 hạt thoát ra.
- `agility` và `agility-tablet` thử 20 thử thách mới, trả phí, thử lại, âm thanh, điểm và thưởng. Mỗi lượt chạy thêm 3.840 mô phỏng gồm 20 thử thách × 32 biến thể × 6 tần số từ 13 đến 120 Hz. `mini-games` kiểm tra 16 thử thách gốc, cuộn đến thẻ cuối, chặn nhấn nhầm, thử cả ba nhóm bài và quay lại đúng vị trí.
- `reef` kiểm tra C05 dính ký sinh và dùng thuốc, C17 bị cá cắn, C18 cạn khí. Hai lần thua phải chờ Retry rồi kiểm tra lại vé, năng lượng và cả 32 hạt.
- `lessons` và `ranks` kiểm tra bộ bài gốc và các hạng. Lệnh `ranks` gọi `PetStarRoutes.sh` với hai nhật ký đường bay ở hồ sơ lớn dần và E10. Kiểm tra 12 mốc lượt thắng mỗi phòng trên cả hai đường bay. Vị trí sao trên bệ động tính theo điểm đáp sau khi kích hoạt chốt trước. [Báo cáo 31 bài](../../../../Tools/Tests/PetCircuitReport.py) thuộc bộ bài trước khi tách Campaign.

Chạy `bash Tools/Tests/PetPlayer.sh adult-slime` để thử 20 phòng kính ở E10. Trong S13, sau cú thứ bảy, đuôi có thể mắc mép khe 35 mm và kéo ngược cơ thể. Khi cả năm công tắc đã sáng, COghe bám lại sàn dưới và chưa hạt nào thoát, [SlimePilot](../World/SlimePilot.cs) thử tối đa ba cú kéo tiếp. Mỗi lần thử ghi `PET_SLIME_RETRY` và được tính vào tổng số cú bật. Vẫn phải thoát đủ 32 hạt trong thời hạn cũ. Hỗ trợ này chỉ dành cho kiểm thử tự động.

## 9. Hiệu năng và thiết bị

Dùng lại camera và bảng vẽ. Giữ 32 hạt vật lý. Không cấp thêm mô hình cơ quan theo số nhịp. Tần số của vòng kiểm thử là bước mô phỏng. Cần thử cảm giác ngắm, nhịp và thời gian E1/E2 trên điện thoại thật.

## 10. Điều kiện mở rộng

Giữ ánh xạ hồ sơ cũ. `Lessons` dùng bit 0–6 cho Sức mạnh, 7–16 cho Campaign, 17–23 cho Sáng tạo, 24–30 cho Sức bền. Hồ sơ v9 chuyển sang giữ quyền vào màn cũ, thành tích và lượt đang chơi với luật thưởng cũ. Kiểm tra riêng hồ sơ đã qua C04 trước khi tách để tránh buộc kiếm lại 20 XP lần đầu.

Bốn Mini games gốc lưu 16 vị trí theo `4 × tier + skill`. Năm trò Linh hoạt mới lưu 20 vị trí riêng theo `4 × game + tier` trong `AgilityClears` và `AgilityBest`. `PetRun.AgilityGame` nhận 0–4, các lượt khác dùng −1. Khi thêm trò, kiểm tra lưu và khôi phục, đường giải, đường phục hồi, không trừ phí hoặc trả thưởng hai lần và số lần thao tác khi tăng độ khó.
