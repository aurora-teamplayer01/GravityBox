# COghe Pet Life · 31 bài luyện tập

## 1. Phạm vi và ý đồ

Ngày 17/12/2026 · [GDD](../../../../PLANS/COGHE_PET_LIFE_GDD.md) · [Hình và video Unity](../../../../Docs/Verification/COghePetLife/OrbitTraining/review.html) · [Nhật ký](../../../../Docs/Verification/COghePetLife/OrbitTraining/checks.txt)

Hồ sơ chung theo [mẫu thiết kế](../../../../Docs/LevelDesign/COghe/LEVEL_TEMPLATE.md). Mỗi hàng ghi mã lưu, bố trí hoặc quy tắc mới, cách giải và số thao tác thành công ở hạng 1. Mã môn/bài bắt đầu từ 0. Trong game đếm từ 1. Sau bài làm quen, yêu cầu thêm quyết định về hướng, vị trí, trí nhớ hoặc nhịp. Kết thúc bằng bài phối hợp. Giữ vị trí thứ hai của Narrow Passage.

## 2. Thứ tự, cơ quan và đường giải

Mốc là cấp chăm sóc gốc. Sau hướng dẫn, bốn phòng kính đầu mở ở Lv3, trong đó ba phòng đầu đã qua. Từ E2, mốc bài thứ hai của từng môn hạ xuống Lv3. Mỗi bài mới còn cần hoàn thành các bài trước cùng môn. Bài đã qua và lượt đang trả phí trên hồ sơ cũ được bảo toàn.

### Sức mạnh · đẩy, nâng, kéo và hãm

| ID | Tên | Mốc | Thao tác ở hạng 1 và mục tiêu |
|---|---|---|---|
| 0/0 | Core Push | 2 | 3 lượt. Đẩy lõi sang phải, thả khi qua vạch. |
| 0/1 | Switchback | 6 | 4 lượt. Đổi phía đẩy phải, trái, phải, trái. |
| 0/2 | Barbell Lift | 11 | 5 lượt. Nâng thanh tạ ba lần, xen hai lần đẩy ngang trái chiều nhau. |
| 0/3 | Pulley Press | 17 | 6 lượt. Kéo dây xuống, nâng, đẩy phải. Kéo dây, đẩy trái rồi nâng. |
| 0/4 | Hill Freight | 25 | 7 lượt. Theo dốc chéo hai phía, kết hợp tời, nâng và đẩy. |
| 0/5 | Dock Control | 34 | 8 lượt. Những trạm có vòng yêu cầu hãm lực, đi quá thì kéo lùi trước khi thả. |
| 0/6 | Power Circuit | 44 | 9 lượt. Phối hợp sáu hướng. Phải hãm đúng khoảng ở mọi trạm. |

### Linh hoạt · điều khiển quỹ đạo

| ID | Tên | Mốc | Thao tác ở hạng 1 và mục tiêu |
|---|---|---|---|
| 1/0 | Glass House · S1 | 2 | 2 lượt. Đáp lên nút vàng trên sàn. Khi cửa mở, bật qua lỗ sáng. |
| 1/1 | Narrow Passage · S5 | 6 | 4–5 lượt. Lướt sát sàn, bám lại, bật lên bậc và luồn qua khe cuối. Giữ nguyên ba khe, không thêm nút. |
| 1/2 | Spring Room · S6 | 9 | 6 lượt. Qua đệm xanh tới vách phải, bật lên trần rồi đáp xuống bệ. Vòng qua mép bệ tới nút ở vách dưới, chạm nút sàn và trượt sang trái. |
| 1/3 | Bank & Slide · S13 | 11 | 7 lượt. Bắt đầu từ vách trái, qua dãy bệ cao thấp rồi rơi xuống sàn. Canh lực để trượt dưới vách. |
| 1/4 | Glass Well · S4 | 14 | 8 lượt. Từ nút dưới đáy, bật chéo qua lại giữa hai vách giếng tới nút trên trần. |
| 1/5 | Tailwind · S11 | 17 | 9 lượt. Từ vách trái lên trần rồi xuống sàn. Đáp lên bậc kính, bật quạt và dùng gió ngang sang vách đối diện. |
| 1/6 | Updraft · S18 | 25 | 10 lượt. Đổi tầng giữa sàn và các bệ thấp, đón luồng gió đi lên rồi trở về hốc bên trái. |
| 1/7 | Drift Pads | 25 | 11 lượt. Đón đầu bục trượt, đáp vào dải xanh ngọc giữa hai mép tím để lên từng tầng. |
| 1/8 | Star Catch | 34 | 12 lượt. Bắt sao giữa đường bay và đáp trúng bục trong cùng một lần nhảy. |
| 1/9 | Slipstream | 44 | 13 lượt. Bù gió đổi chiều, bắt sao và chạm dải bám hẹp hơn. Đáp đúng ở tầng 13 để lấy kẹo. |

### Sáng tạo · nhận dạng, suy luận và nối đường

| ID | Tên | Mốc | Thao tác ở hạng 1 và mục tiêu |
|---|---|---|---|
| 2/0 | Shadow Match | 2 | 3 lượt. Chạm hình trùng bóng hoặc kéo nó vào khuôn. |
| 2/1 | Missing Beat | 6 | 4 lượt. So hai nửa dãy lặp để tìm dấu bị khuyết. |
| 2/2 | Memory Lab | 11 | 6 lượt. Ghi nhớ trước khi chạm, mở ba cặp giống nhau. Cặp đúng giữ nguyên. |
| 2/3 | Echo Code | 17 | 7 lượt. Nhớ và chạm lại chuỗi. Chạm mã để xem lại khi cần. |
| 2/4 | Ink Pipes | 25 | 9 lượt. Mỗi chạm xoay một phần tư vòng. Dẫn mực từ giọt đến sao. |
| 2/5 | Twin Pipes | 34 | 12 lượt. Tìm chỗ rẽ nhánh để cả hai sao cùng sáng. |
| 2/6 | Lab Remix | 44 | 17 lượt. Tìm hình, ghép đôi, nhớ mã và giải hai bảng ống liên tiếp. |

### Sức bền · giữ nhịp

| ID | Tên | Mốc | Thao tác ở hạng 1 và mục tiêu |
|---|---|---|---|
| 3/0 | Track Steps | 2 | 4 lượt. Chạm Step lúc sao ở trong dải sáng. |
| 3/1 | Twin Tracks | 6 | 5 lượt. Luân phiên chân trái và phải theo nhịp. |
| 3/2 | Pace Change | 11 | 6 lượt. Đọc khoảng cách mới giữa hai nhịp trước khi đổi chân. |
| 3/3 | Hurdle Run | 17 | 7 lượt. Nhảy qua rào ở nhịp ba và sáu. |
| 3/4 | Low Clearance | 25 | 8 lượt. Nhảy qua rào rồi cúi tránh thanh cao. |
| 3/5 | Hill Climb | 34 | 9 lượt. Bước cùng bên hai lần, qua dốc tăng tốc và cúi tránh. |
| 3/6 | Lab Marathon | 44 | 10 lượt. Nhảy đôi, cúi, đổi chân và lên dốc trong một đường chạy. |

## 3. Không gian và luật tiếp xúc

Phòng tập dùng khung dọc 390 × 844 chính diện. Dành vùng đầu cho tạm dừng và thử lại. [GlassHouse](../World/GlassHouse.cs) lấy bệ, gió và cửa từ cảnh chơi. COghe bám được trên kính trần. Vật liệu tím trượt, đệm xanh lục nảy, xanh lam là gió. [GlassLayout](../Editor/GlassLayout.cs) chỉ bổ sung cơ quan vào các bản sao trong Pet Life. Giữ nguyên cảnh nguồn và thứ tự S1 → S5 → S6 → S13 → S4 → S11 → S18.

**Kéo rồi thả trong bảy phòng kính.** Khi bé đã bám, đặt ngón tay ở bất cứ đâu trong vùng chơi, kéo ngược hướng muốn bật và thả. Xem đường chấm và phần trăm lực khi kéo. Mỗi lần thả tạo một cú bật liên tục. Từ đó trọng lực, gió, độ nảy và các mặt kính quyết định quỹ đạo cho tới lần bám tiếp theo. Bỏ hẳn bước dừng giữa không trung để ngắm lại.

**Nút nhấn và cửa.** [GlassCircuit](../GlassCircuit.cs) chỉ nhận nút vàng hiện tại khi ít nhất hai hạt của bé tì vào đúng mặt nút. Các nút ở lượt sau còn mờ. Nút vừa nhấn lún xuống, chuyển xanh ngọc và hiện dấu ✓. Có thể chạm nút trong lúc trượt rồi đi tiếp ngay. Nút cuối mở hai cánh cửa chắn lỗ. Vượt qua một nút chưa sáng hoặc bật hụt thì quay lại từ vị trí vừa đáp, các nút đã nhấn vẫn sáng. Mặt trên bậc kính mới cho bám, các cạnh và mặt dưới trơn.

**Khung nhìn.** [GlassFollow](../World/GlassFollow.cs) di chuyển theo COghe theo cả hai trục, giữ nguyên góc chính diện. Camera đứng yên lúc kéo và tạm dừng, theo đà bay sau khi thả, chuyển về lỗ khi bé bắt đầu thoát. Giảm chuyển động bỏ phần đón trước hướng bay. [Mũi tên vàng](../World/GlassCircuitArt.cs) chỉ nút kế tiếp ngay cả khi nằm ngoài khung. Khi mở cửa, hướng dẫn ưu tiên sao còn thiếu rồi mới đến lối ra.

**Ba bài nhảy bục.** Kéo ngang chọn điểm đáp rồi thả. Tính trước cả quãng bục trượt trong 0,73 giây bay. [Khung nhìn](DriftPads.cs) đi lên theo cú nhảy, các vạch đo và bục trôi xuống cùng nhau, thanh điều khiển giữ nguyên vị trí. Đáp trúng thì bé đi cùng bục vừa chạm. Hụt thì camera theo bé về bục vừa rời. [Viên kẹo trên bục cuối](PetTrainingArt.cs) chỉ bay vào miệng bé khi đáp hợp lệ, gồm cả bắt sao ở Star Catch và Slipstream. Kẹo là hiệu ứng về đích, không cộng thêm tài nguyên.

## 4. Hoàn thành và phục hồi

- Kéo thùng hoặc thanh tạ trực tiếp hoặc dùng ô điều khiển phía dưới. Kiểm tra độ dài, độ lệch, điểm hãm khi nhả. Không tính một lần giữ thành nhiều nhát.
- Đường chạy nhận một lần chạm mới mỗi bước. Nhịp hụt lặp lại, giữ các bước đã xong. Bệ trượt tính cả thời gian bay, kiểm tra sao khi cắt giữa cung và bù thời gian vượt khung khi đáp.
- Bảng trí nhớ cho xem trước tới khi bắt đầu. Mã sai giữ phần đúng. Ống xoay thêm một vòng được. Không giới hạn thời gian giải.
- Phòng kính yêu cầu mở cửa nếu có, đủ 32 hạt ra ngoài và đủ sao của hạng hiện tại. Retry đặt lại nút, cửa và camera, giữ sao đã bắt trong lượt. Nếu thiếu sao có thể chọn chơi bài gốc. Lượt thoát đầu trong hướng dẫn luôn miễn phí khi thử lại. S13 báo đói trước khi tính phí.
- Tạm dừng huỷ động tác dở. Retry làm lại bài trong cùng lượt. Sau hai lần sai liên tiếp, bài canh lực, nhịp và bệ cho thêm dung sai.

## 5. Luồng dữ liệu

[LifeTrain](../LifeTrain.cs) quản lý vào phòng, trả phí và kết quả. [PetExercise](PetExercise.cs) điều phối [tải](CorePress.cs), [bệ](DriftPads.cs), [câu đố](InkShapes.cs) và [đường chạy](TrackRun.cs). [PetLifeModel](../Model/PetLifeModel.cs) ghi nhận bài đã qua và số lượt thắng của từng mã. Pose, số vây, gạc hoặc đuôi không đổi lực và vùng trúng. Sự thay đổi chỉ thuộc Pet Life.

## 6. Đọc hình

Hướng đẩy thể hiện trên cả cơ quan và vùng ngón cái. Nhịp dùng biểu tượng chân, nhảy, cúi và ngôi sao chạy qua dải. Mỗi hình ghép có đường nét riêng. Mạch nối sáng dần từ nguồn. Thú đặt dưới bảng câu đố. Giữ hình dáng thân, mắt, phản ứng trước khi bật, vui khi đúng và hụt hẫng khi trượt. Các bề mặt dùng chung lớp vẽ [PetExerciseArt](PetExerciseArt.cs).

## 7. Độ khó và kinh tế

So số động tác giữa các bài **cùng hạng**. Các số trong bảng là đường giải tham khảo. Mỗi lần kéo thả tạo lực tính một thao tác. Chạm nút, nảy qua đệm hay trượt qua cửa trong cùng cú bật không tính thêm. Người chơi có thể tìm đường ngắn hơn. Hai bài cùng số lần kéo vẫn đòi hỏi kỹ năng khác nhau, chẳng hạn Glass Well cần liên tục đổi vách trong lúc leo cao. Không tính những lần kéo sai chủ đích của bài test.

Mỗi bài có 5 hạng riêng. Mix xoay đề ở hạng 5. Phòng kính có 0, 1, 2, 2, 3 sao theo hạng và 8 bộ ba sao. Các bài khác đổi hướng tải, nhịp, dung sai, bố trí ký hiệu, số cặp và độ dài mã. Ở hạng 5, đường giải Sáng tạo cần 3, 4, 10, 11, 13, 16, 27 thao tác.

Bắt đầu lượt tập thường trừ 4 No, tối đa 3 Sạch, 12 Năng lượng một lần. Nhận 4 điểm môn chính, 1 điểm bổ trợ, 5 Drops và 1 tinh thạch trước E9. Pause → Play original giữ hạng và phần thưởng. Ba phòng hướng dẫn đầu tính chung một lượt, tiêu 21 No, 3 Sạch và 12 Năng lượng.

## 8. Kiểm chứng

Chạy từ gốc dự án. PetGestures.sh thử 24 bài ở 15, 30, 60, 120 Hz, chín trạng thái thắng, cả đường giải trực tiếp lẫn thao tác lạc hướng và huỷ. PetPlayer.sh dùng Unity macOS với đầu vào mô phỏng, kiểm tra chi phí, số lượt trả thưởng, đường bay và thoát, kể cả khi kéo sai. PetStarRoutes.sh dùng hai nhật ký bay để kiểm tra 154 cách bố trí. [Báo cáo](../../../../Tools/Tests/PetCircuitReport.py) kiểm tra 31 bài theo từng hạng tham chiếu và xuất hình thật từ player.

Chạy `bash Tools/Tests/PetPlayer.sh adult-slime` để thử bảy phòng kính ở E9. Trong S13, sau cú thứ bảy, đuôi có thể mắc mép khe 35 mm và kéo ngược cơ thể. Khi cả năm công tắc đã sáng, COghe bám lại sàn dưới và chưa hạt nào thoát, [SlimePilot](../World/SlimePilot.cs) thử tối đa ba cú kéo tiếp. Mỗi lần thử ghi `PET_SLIME_RETRY` và được tính vào tổng số cú bật. Vẫn phải thoát đủ 32 hạt trong thời hạn cũ. Hỗ trợ này chỉ dành cho kiểm thử tự động.

## 9. Hiệu năng và thiết bị

Dùng lại camera và bảng vẽ. Giữ 32 hạt vật lý. Không cấp thêm mô hình cơ quan theo số nhịp. Tần số của vòng kiểm thử là bước mô phỏng. Cần thử cảm giác ngắm, nhịp và thời gian E1/E2 trên điện thoại thật.

## 10. Điều kiện mở rộng

Thêm bài phải giữ ánh xạ hồ sơ cũ. Hiện 31 bài dùng bit 0–30. Kiểm tra lưu trước khi thêm mã khác, đồng thời bổ sung đường giải, đường phục hồi, kiểm tra không trừ phí hai lần và số lần thao tác khi lên hạng.
