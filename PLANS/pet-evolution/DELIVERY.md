# Từ nhánh Slime tới bản Pet chơi thử được

[Thiết kế](../COGHE_PET_EVOLUTION_PLAN.md) · [Mỹ thuật và hình thái](GENOME.md) · [Mô phỏng](RESULTS.md) · [Bản thử SVG](lab.html)

**Điểm bắt đầu** — nhánh `codex/coghe-pet-evolution` từ `claude/slime-s9-s20` tại `75f5f9f3`. Tài liệu này mô tả việc sắp làm. Chưa sửa scene, save hay luồng sản phẩm trong Unity. Bản đầu là cấu hình Pet riêng trong cùng repo, có đường quay lại Slime cũ để so. Không thay app đang bán cho đến khi thử được chuyển dữ liệu và độ hấp dẫn.

## 1. Phần có thể tận dụng và phần cần cô lập

| Hiện trạng ở commit gốc | Cách làm cho bản Pet | Lỗi cần bắt |
|---|---|---|
| [Product UI](../../Assets/_Game/Venom/Runtime/Product/COgheProductUI.cs), [VenomCampaign](../../Assets/_Game/Venom/Runtime/VenomCampaign.cs), [save](../../Assets/_Game/Venom/Runtime/VenomCampaignSave.cs) đưa người chơi vào campaign, Home sau boss. Vào Home có thể reset bài | Tạo điểm vào Pet độc lập. Cấu hình build chọn Pet hoặc Slime. Sau age gate và intro, Pet tải phòng. Bắt đầu môn mới nạp scene thích hợp, rời màn qua một luồng quyết toán | Skip intro nở một lần. Về Home lúc Pause cần xác nhận bỏ lượt. Đóng app không tự tạo kết quả hay đặt lại tiến độ |
| [SlimeControl](../../Assets/_Game/Venom/Runtime/Slime/COgheSlimeControl.cs) phân biệt trial, compare và campaign. S1–S20 dùng `coghe.slime.campaign` | Dùng adapter Thoát hộp truyền ID màn ổn định vào Slime. Giữ luật bám, lực, khu kéo, camera theo bài và điều kiện qua. Lưu trạng thái luyện theo hồ sơ Pet ngoài thứ tự campaign | Không đổi ProgressKey để ép luồng. Không gọi HUD thử nghiệm, auto-next, tutorial hay reward cũ sau khi đã trả kết quả cho Pet |
| [HomeRoom](../../Assets/_Game/Venom/Runtime/Home/COgheHomeRoom.cs), [HomeItems](../../Assets/_Game/Venom/Runtime/Home/COgheHomeItems.cs) có 14 đồ theo mốc 10–65. [Toys](../../Assets/_Game/Venom/Runtime/Home/COgheToys.cs) có 5 đồ quà theo chương. [Bonus](../../Assets/_Game/Venom/Runtime/Home/COgheBonus.cs) có tim, táo, bóng | Dùng model, điểm đứng, cử chỉ và từ vựng cũ. Cấp Pet quản lý quyền thử và mua riêng. Dựng mới bếp, tắm, nhà kính, chỗ ngủ bằng chung vỏ phòng và các cụm thay thế | Không cắt cơ hội chơi sau S20. Vật phải đã có hoặc được cho mượn khi pet hỏi. Xoay nền không cướp động tác đang chơi với đồ |
| [Energy](../../Assets/_Game/Venom/Runtime/Home/COgheEnergy.cs) có một thanh năng lượng. [Personality.Home](../../Assets/_Game/Venom/Runtime/Personality/COghePersonality.Home.cs) có thể từ chối vì đói | Pet có một nguồn trạng thái năm nhu cầu, điều phối hành vi qua lệnh biểu cảm. Khi đói vẫn ôm, ăn, rửa, ngủ, hồi sinh được. Phục hồi animation theo ưu tiên khi thoát Pause | Không chạy song song hai đồng hồ đói. Không trừ cả năng lượng cũ và chi phí mới |
| [Shop UI](../../Assets/_Game/Venom/Runtime/Product/COgheProductUI.Shop.cs) thưởng theo lần thắng đầu. [Shop](../../Assets/_Game/Venom/Runtime/Shop/COgheShop.cs) lưu Drops và sở hữu | Giữ một sổ giao dịch cho Pet. Một lượt tập đạt trả gói cơ bản kể cả khi lặp. Phần thưởng lần đầu ở Pet chỉ là quyền, huy hiệu, kỷ niệm hoặc vật cụ thể | Một lần thắng không đồng thời nhận tiền theo cơ chế cũ và mới. Không đổi giá đồ cũ khi chỉ thay cấp mở |
| [Style](../../Assets/_Game/Venom/Runtime/Customize/COgheStyle.cs) có định danh ngắn và mực bám số hạt | Giữ mực và đồ đội đã sở hữu. Khoá nở mới, lịch tiến hoá mới. Tách mực gốc, lớp phủ tự chọn, màu cho mesh phụ | Không reset màu khi thay trang phục hoặc LOD. Không suy ra genome từ ID quảng cáo hay từ lịch sử mua |
| [Privacy](../../Assets/_Game/Venom/Runtime/Shop/COghePrivacy.cs) phân biệt tuổi, quyền và revision | Giữ nguyên cổng, cho bản thử chạy hoàn toàn cục bộ. Các tính năng chăm, tập, hồi sinh, tiến hoá, xem album không yêu cầu SDK bên ngoài | Không bật quảng cáo, Analytics, quyền chia sẻ hoặc đo quảng cáo bằng một cờ mới trong save Pet |

### Mốc thay thế tại Home

Đây là bảng ánh xạ đề xuất ở chế độ Pet. Cấp cho phép tiếp cận khác với quyền sở hữu. Giữ nguyên ID và các món đã mua hoặc đã được tặng. Bóng có sẵn ngay. Giường cơ bản và gương nắng có sẵn trong phòng chăm dù chưa mua đồ trang trí. Đồ trong bảng vẫn giữ giá hiện tại nếu đang bán. Kiểm tra quỹ sau khi nhập bảng giá thật.

| ID | Mốc Slime/campaign hiện dùng | Mốc Pet | Cách dùng lại |
|---|---:|---:|---|
| BALL | 10 | 1 | Bóng nhập môn miễn phí |
| DUMBBELL | 12 | 3 | Chơi tạ, không khoá môn Mạnh |
| BED | 16 | 3 | Chọn giường trang trí khi ngủ |
| MIRROR | 18 | 2 | Vẽ theo hình |
| SWING | 21 | 5 | Đẩy theo nhịp, đỡ khi đáp |
| SLIDE | 24 | 7 | Xoè vây hoặc thu mai khi trượt |
| TV | 28 | 9 | Chiếu lại trang truyện cục bộ |
| XYLOPHONE | 32 | 11 | Gõ và đáp nhạc |
| TRAMPOLINE | 38 | 14 | Đáp theo nhịp bóng |
| HAMMOCK | 43 | 16 | Chọn tư thế ngủ cuộn |
| WHEEL | 49 | 19 | Đua bóng của chính mình |
| AQUARIUM | 54 | 23 | Đàn cá tương tác, mở rộng thành Hồ sao Lv28 |
| SHADOW_LAMP | 59 | 12 | Sân khấu bóng |
| TROPHY | 65 | 20 | Tủ cúp cơ bản. Thắng S20 nhận bệ đặc biệt riêng |

Năm quà Hiểu COghe theo thứ tự `TOY_DRUM / TOY_HORN / TOY_BALLOON / TOY_TOP / TOY_MUSICBOX` ở Lv4/6/8/12/18. Tặng qua bài tương tác tương ứng, miễn phí và không bắt mua. Nếu đã có, chỉ phát hoạt cảnh. Nếu bỏ lỡ có thể mở lại từ ngăn chơi. Xét quyền earned cũ trước khi đổi nguồn mốc. Không dùng bảng 10–65 để mở khoá hình thái.

## 2. Tổ chức mã và lưu dữ liệu

**Mô-đun đề xuất.** Viết luật C# thuần có thể chạy EditMode, dùng đồng hồ và bộ sinh được truyền vào. Unity đọc kết quả để trình diễn.

- **PetSession** giữ một trạng thái hợp lệ giữa các phòng. Từ Home sang Care, Play, Train hoặc Grow rồi trở về. Chỉ Train được tạo mã lượt và chỉ Grow được chốt hình. Bảng tạm dừng không tự thoát phiên.
- **CareRules** tính suy giảm, ticket nhu cầu, tín hiệu kế, điều kiện vào sân và cứu. **TrainingRules** xác thực kết quả môn, đóng lượt, thưởng, phí và mốc. **ProgressionConfig** chứa các bảng giá, ngưỡng, ID, phiên bản dùng chung với máy dự báo. Cấu hình lỗi từ chối nạp và dùng bản tốt gần nhất.
- **EvolutionRules** trả về danh sách còn thiếu, họ, gene và khoản trừ. **PetAppearance** chỉ đọc hình đã chốt và chủ động co giãn. **HomeDirector** phát cử chỉ, âm thanh, chuỗi kỷ niệm. Thứ tự ưu tiên cứu → thao tác đã nhận → mừng tiến hoá → tín hiệu nhu cầu → nghịch tự do. Cho bỏ qua diễn mà không hủy phần đã lưu.
- **TrainingAdapter** nhận môn, độ khó, giao diện trợ năng và tâm trạng đã chốt. Trả về trạng thái đạt, thất bại hoặc bỏ dở và kết quả phụ theo mã lượt. Không được tự ghi tiền. **PetStore** đọc, xác thực và ghi một ảnh trạng thái thống nhất.

| Nhóm trong hồ sơ phiên bản 1 | Trường tối thiểu |
|---|---|
| Danh tính | Phiên bản schema, phiên bản luật, khoá nở nội bộ, revision, trạng thái nở, lần nhập từ save cũ |
| Sức khoẻ | Năm trị số có phần lẻ, năm mã yêu cầu và trạng thái thanh toán XP, mốc giờ UTC cao nhất, ngủ/gửi chăm, trạng thái nguy cấp, số lần từ chối hợp lệ và mốc gần nhất |
| Tăng trưởng | XP, bốn tổng 64 bit, tổng tại lần biến hình trước, số lượt mới, E, bài cao nhất theo từng môn, danh sách ID từng đạt, bài đang tạm dừng |
| Tài sản | Drops, khoản để dành là tập con của Drops, Lõi Sao, vật đã có, trang bị, mực tự chọn. Không tạo tiền khi chuyển quỹ |
| Ký ức | Mốc Hiểu, tối đa 3 thói quen gần đây và mẫu 5 lần, lịch hình đã chốt, thẻ album dựng lại từ công thức, trạng thái hoạt cảnh chờ phát |
| An toàn ghi | ID phiên liên tục, giao dịch cuối, lượt đang mở, revision lúc mở, mã kết quả từng quyền nhận một lần. Không đưa tuổi, lựa chọn quyền hoặc ID quảng cáo vào hồ sơ hình thể |

**Trình tự ghi.** Nhận ý định kèm revision và ID → từ chối bản lặp hoặc sai trạng thái → tính hồ sơ mới trong bộ nhớ → kiểm bất biến → ghi file tạm có revision và checksum, flush và thay nguyên tử kèm bản tốt trước đó → cập nhật UI và phát hoạt cảnh. Giữ hai bản hợp lệ khi nền tảng không hỗ trợ thay nguyên tử. Huỷ ghi nếu thiếu dung lượng. Khởi động chọn revision hoàn chỉnh cao nhất. Với lượt tập, chỉ nhận kết quả cho đúng lượt đang mở và đóng lượt trong cùng bản ghi. Với E, cần đúng E kế tiếp và revision của bản xem trước. Bị gián đoạn sau ghi thì cho xem lại, không thưởng hoặc trừ lần hai. Không dựa vào Animation Event để quyết toán.

**Thời gian.** Dùng đồng hồ đơn điệu trong phiên. Dùng UTC giữa phiên, trừ đoạn ngủ hay gửi chăm, xử lý tối đa 24 giờ, cập nhật mốc đã dùng kể cả khi giới hạn. Nếu đồng hồ lùi, không thưởng, không phạt thêm. Có đường sửa khi ngày máy sai xa mà không lặp phần thưởng. Ngưỡng nguy cấp không tính số lần từ chối lúc ứng dụng bị tắt, mất focus, mở lại trang hoặc bị treo. Hồi sinh xoá yêu cầu cũ để không cộng XP lần hai.

**Nhập dữ liệu cũ và quay lại.** Bản thử dùng hồ sơ tách biệt. Sao lưu nguồn một lần, nhập đọc từ save Slime, đồ cũ, đồ quà đã đủ điều kiện, Drops, mực và phụ kiện. Giữ bài đã mở theo ID, không bắt chơi lại để qua cổng Lv. Cho nở ở E0, không suy diễn điểm luyện từ số màn đã qua. Cho phép bỏ qua bài chỉ tay cơ bản, vẫn có việc chăm và hai lượt đầu. Không cộng tài sản mỗi lần đổi chế độ. Không ghi ngược bản thử vào save cũ. Khi tắt cấu hình Pet, game cũ đọc đúng dữ liệu cũ. Trước chuyển thật lên store, chốt một chủ sở hữu duy nhất cho ví, mã mua và biên lai, cùng đường nâng và hạ phiên bản đã test. Không phát hành hai bản cùng tiêu một số dư độc lập.

## 3. Phạm vi và thứ tự sản xuất

Ước lượng để lên lịch cho một lập trình Unity toàn thời gian, một hoạ sĩ 3D/animation phối hợp và QA theo đợt. Cần ước lượng lại sau khi có mẫu lưới đầu. Mỗi chặng có quyền dừng để sửa giả thuyết. Không hứa ấn định ngày phát hành.

| Chặng | Thời lượng dự kiến | Giao được gì | Điều kiện đi tiếp |
|---|---|---|---|
| 0 · Thử bằng giấy và HTML | 2–3 ngày | Dùng trang phác có sẵn, hai tranh, storyboard phản ứng khi thiếu chăm, chọn một bé để nhận diện | Người thử hiểu tập gì sẽ đổi phần nào, nhận được cùng bé sau khi tắt màu |
| 1 · Rủi ro đồ hoạ | 5–8 ngày | Một phòng, E0, một Quỷ lướt E3 và Dơi tinh vân E6. Đủ ba pose, bắt bóng, co gọn vào S1. So mesh gắn với nguồn da thêm | Không vỡ mắt, không kẹt chi, qua S1 bằng cùng chuỗi kéo, không vượt ngân sách đo |
| 2 · Phiên đầu | 2–3 tuần | Home, ăn, tắm, bóng, hai phòng chăm còn lại ở mức mẫu, bốn bài tập đầu, E0→E1, đủ mầm cho các tổ hợp có thể đạt, album hai khung, lưu an toàn | Chơi từ save trắng không can thiệp, xem trước đúng, E1 trong buổi đầu, trở về tương tác khác trước |
| 3 · Bản thử 7 ngày | 3–4 tuần | Bốn phòng 3D và phòng chơi, 4 môn × 3 biến thể, nối S1–S20, bổ trợ, E1–E3 đủ 11 họ, quỹ, dỗ/cứu, sáu tương tác cơ bản, thử trên điện thoại và tablet | Kiểm tra bảy ngày, không có ngõ cụt về tài nguyên, không mất save, người chơi tự chọn hướng tập. Nếu chạm trần E3 thì vẫn tích luỹ điểm và chơi tiếp, không thu tiền cho E4 |
| 4 · Thử chiều sâu | 4–6 tuần, tuỳ kết quả | Từng gói E4–E6 rồi E7–E10, thêm đồ chơi, Hiểu, thử hai trò mới theo dữ liệu. Album truyện, xuất ảnh do người lớn kiểm soát nếu đã duyệt | Thấy đổi dáng dù chuyên một môn, nhận ra khi đổi hệ. Đủ nội dung cho thử 30 ngày, không ép mua |
| 5 · Sau khi chứng minh giá trị | Ước lượng riêng | E11+, thư viện gene mới, tuần thử thách, bổ sung hành vi theo đồ cũ, nghiên cứu backup đa máy và clip | Có người muốn giữ kỷ niệm hoặc chủ động khoe. Mọi thay đổi dữ liệu và nền tảng được rà soát riêng |

**Bản nên build đầu tiên để quyết định đầu tư** là chặng 1. Chỉ cần búng bóng cho một bé nhỏ và một quái vật trưởng thành, xoay nhìn hai bên, cho quái vật co lại đi qua cửa S1 rồi trở về. Nếu không nhận ra cùng một bé hoặc cánh chỉ là phụ kiện bất động, sửa trước khi dựng các phòng còn lại.

## 4. Kế hoạch test có điều kiện dừng

### Tự động

1. **Luật.** Kiểm 24,99 và 25 No/Pin, 14,99 và 15 Sạch/Nắng, các biên 19/20/39/40/69/70 Vui. Nhu cầu 60 mở ticket, 74,99 chưa thưởng, 75 thưởng một lần. Chăm sớm, hai ngón, gọi callback 2 lần, Retry, Force Quit, hẹn giờ ngủ, offline 1 giờ/24 giờ/7 ngày/30 ngày, đổi ngày và múi giờ. Chơi Tiếp khi không còn gì trong ví.
2. **Tiến hoá.** Biên 1.000/1.001, 2.799/2.800, 1.400/1.401 điểm quy đổi. Kiểm 11 họ, mọi cặp hai lượt đầu, lịch trong [hồ sơ](GENOME.md), cùng điểm khác lịch, cùng lịch khác bé, giấu màu, đổi mực không đổi mesh, không cho chốt khi thiếu đúng một điều kiện. Mở hai bảng Grow trên cùng revision. Nhấn xác nhận rồi tắt máy ở mọi bước ghi.
3. **Kinh tế.** Người thích một trò, đổi hướng muộn, quên chăm, dùng đồ miễn phí, trợ năng, tiêu tiền sát mốc, không mua, gia đình chơi 1 lần/tuần. Chạy lại [kịch bản Node](simulate.cjs) mỗi lần chỉnh luật. Xuất fixture so JS với C# trước khi đổi nguồn chuẩn sang Unity. Giữ cấu hình sản phẩm một nơi.
4. **Hồi quy.** Dùng [kiểm thử hiện tại](../../Assets/_Game/Tests/PlayMode/COgheSlimeProductTests.cs) cho Slime cũ, bổ sung PlayMode riêng cho Pet. Replay cùng chuỗi input tại các tick cố định ở E0/E3/E10 trên S1–S20. So số hạt qua, trạng thái cuối, sai số vị trí và thứ tự cơ quan. Có lượt kéo ngoài khu chạm, Retry, ra vào Home, đổi app, kéo nhầm vào đồ, camera follow, cửa hẹp và boss. Nếu thêm màn, dùng [quy tắc](../../Docs/COGHE_LEVEL_DESIGN_RULES.md) cùng [hồ sơ từng màn](../../Docs/LevelDesign/COghe/LEVEL_TEMPLATE.md), test giải và đi lang thang tìm kẹt.
5. **Dữ liệu.** Save cũ chưa mở Home, sau S10, sau S20, đã có đồ từ campaign 65 màn, đã tô mực, save hỏng một bản, thiếu bộ phận sau nâng version, hết đĩa và nhập lại. So số dư, tên vật, quyền, vị trí màn và mực trước/sau. Ngăn mất dữ liệu là điều kiện bắt buộc.
6. **Riêng tư.** Kiểm từng nhóm tuổi, chưa chọn, từ chối, đổi lựa chọn lúc callback đang chờ, mất mạng. Bản thử không gửi sự kiện, không dùng ad ID, không chia sẻ tự động. Quay lại từ bảng chia sẻ không có thưởng hoặc lượt luyện giả.

### Đo hiệu năng trên máy

[Ngân sách đo cũ](../../Docs/Verification/AlienPetOptimization20261029/native-cpu-budget.md) từng cho thấy dựng da tốn CPU ở Spatial. Cần đo lại từ đầu trên Slime. Không dùng con số Spatial để tuyên bố FPS của Pet.

- Cùng chip, cấu hình đồ hoạ, chế độ điện, phiên bản Unity, cảnh và thao tác. Đo nền Slime, Pet E0, E3, E6 và E10 giả lập. OPPO CPH2591, iPhone đang hỗ trợ và ít nhất một tablet Android hoặc iPad. Dùng Development build với Profiler xác định mục tốn, đối chiếu release build cho frame time.
- Làm nóng 60 giây, mỗi bài 3 lượt × 120 giây. Đứng yên, vuốt, bắt bóng, đổi phòng, bung cánh, phát lại tiến hoá, kéo liên tục trong S1 và màn nặng nhất sau khi rà S1–S20. Chạy thêm 20 phút để bắt nóng máy, rò bộ nhớ và giật do cấp phát. So median, p95, p99 frame time, số khung >50 ms, main/render/GPU, GC, bộ nhớ cao nhất, draw calls, thời gian dựng da và tải.
- Mục tiêu thử 60 Hz với p95 ≤18 ms trên máy đủ sức. Nếu máy nền chỉ đạt 30 ổn định, dùng chế độ 30 với p95 ≤35 ms và tránh dao động. Cùng mức khóa khung, thời gian CPU dựng da p95 không tăng quá 10% so với nền, mã Pet không cấp phát managed mỗi frame khi lặp ổn định. Tách lúc tải cảnh khỏi gameplay và ghi riêng thời gian tải. Nếu trượt, giảm hiệu ứng, số nguồn phụ, tần suất chi tiết, rồi mới xét hạ mức khung. Không giảm tick vật lý hoặc thay đổi cách thắng để đổi FPS.
- Lưu đường dẫn build, hash, thiết bị, ảnh, bảng khung hình, thao tác tái hiện và lỗi còn mở vào thư mục Verification của đợt chạy, phân biệt kết quả thật với mục tiêu này.

## 5. Chứng minh người chơi muốn nuôi và khoe

**Vòng đầu 16 người thử**, cân bằng nhóm 9–12 và 13–15 có phụ huynh đồng ý, giám sát. Chơi tại chỗ bằng hồ sơ thử không gắn thông tin cá nhân. Trước đó test nội bộ với người lớn. Đây là ngưỡng quyết định thiết kế cho vòng nhỏ, không đủ để suy rộng ra thị trường.

| Bài thử không chỉ tay | Tín hiệu nên thấy | Nếu hụt |
|---|---|---|
| Đưa bé đói rồi bẩn, hỏi “Con định làm gì?” | ≥13/16 tự giải quyết hai nhu cầu đầu. ≥12/16 đến E1 trong 12 phút | Chỉnh tín hiệu cơ thể và thao tác trước khi thêm chữ hoặc nút |
| Sau E1 cho chọn hướng kỳ tới, không giải thích công thức | ≥12/16 dự đoán đúng môn cho bộ phận họ muốn. ≥12/16 nhận ra hướng trội từ bóng quái | Cho xem hai dự báo cụ thể, chỉnh dáng có đường biên khác |
| Bốn bé cùng lịch tập khác khoá, bỏ màu, mũ và âm thanh | ≥13/16 nhận ra bé mình sau một đoạn chơi khác | Thay đổi tỷ lệ lõi, dáng vây, nét râu. Đừng tăng số chấm li ti |
| Cùng bé, làm hai bản sao thử, đổi lịch tập, giữ khoá | ≥12/16 nhận ra lý do đổi hình và ít nhất một nét giữ lại | Tăng tính kế thừa, hạn chế thay quá nhiều nét trong một kỳ |
| Đặt quả bóng cũ vào phòng sau tiến hoá rồi im lặng | ≥10/16 tự thử chơi lại bằng chi mới. Ghi lại câu người chơi tự kể | Tạo tương tác cần chi mới trước khi thêm mini game |
| Trở về khi bé kiệt, ví rỗng. Thử hai cách thể hiện bằng tranh | Ai cũng biết đường cứu, không ai nghĩ phải trả tiền hoặc mất vĩnh viễn | Dừng cảnh chết nếu gây sợ hoặc hiểu nhầm. Dùng kén làm mặc định cho lượt thử tiếp |

**Thử 7 rồi 30 ngày.** Định nghĩa D0 là ngày nở, D1/D7/D30 là có thao tác chăm, chơi, luyện hoặc xem kỷ niệm đúng ngày đó trên số hồ sơ nở cùng nhóm đã đủ thời gian, theo múi giờ ban đầu. Tách quay lại chỉ mở app. Theo dõi thời gian đến chăm đúng đầu tiên, tỷ lệ Care → Train → E1 → dùng lại đồ cũ, số người kẹt ở mỗi điều kiện trên 2 phiên, tỷ lệ luyện tự chọn, phân bố 11 họ, tần suất lặp một họ, quay lại sau vắng dài. Phân biệt chủ động giữ E với chưa đủ tiền. Thử một biến mỗi đợt, trước tiên là lộ bóng dự báo hay lộ cả chuyển động. Không suy từ mẫu nhỏ ra D30 hay doanh thu.

**Kiểm tra sức lan truyền.** Ở buổi có phụ huynh, đưa một trang truyện che lời giải. Đếm người tự hỏi cách nuôi hoặc tự muốn cho người khác xem. Cho bạn đoán môn rồi thử nuôi ra dáng tương tự. Khi có xuất ảnh hợp lệ, với mẫu người lớn tự nguyện mới đo lượt mở album → xem trước → chọn xuất. Chọn xuất chưa chứng minh gửi thành công hoặc có thêm lượt cài. Không đọc danh bạ, không gắn mã theo dõi vào ảnh của trẻ, không yêu cầu mời bạn để mở đồ.

**Kinh tế và giới hạn.** Trước mắt không cần thêm IAP hoặc ad placement. Sau khi chứng minh giá trị mới thử trang trí phòng, hiệu ứng mực, bìa truyện và bộ nhạc. Không thu tiền để chữa, đổi gene, cứu pet, mở chỉ số cơ bản hoặc xem dáng trước khi chốt. Giữ quyền theo cấu hình build hiện có. Dữ liệu nghiên cứu với trẻ dựa vào quan sát có đồng ý. Chỉ xem xét telemetry tối thiểu ở bản sau cho người lớn opt-in, không gửi khoá nở, chuỗi gene, thao tác thô, tên hay nội dung ảnh. Trước bất kỳ luồng chia sẻ thật nào đối chiếu [Google Play Families](https://support.google.com/googleplay/android-developer/answer/9893335?hl=en) và [App Review Guidelines của Apple](https://developer.apple.com/app-store/review/guidelines/) theo nhóm tuổi và thị trường thực tế. Thiết kế này chưa phải chứng nhận tuân thủ.

## 6. Cách xem hồ sơ hiện có

- Mở [lab.html](lab.html) ngay trên máy, giữ hai tệp JS bên cạnh. So hai bé cùng điểm bằng nút **Thử bé khác**. Bật **Xem bóng**, thay hướng tập, đổi mốc và thử nhuộm lại.
- Từ gốc repo chạy `node PLANS/pet-evolution/simulate.cjs` để in lại [kết quả giả lập](RESULTS.md). Không cần cài package, không tải hay ghi dữ liệu game.
- [Concept](comic-monsters.png) và [dòng tiến hoá](comic-lineage.png) định hướng art. [Mô tả tạo hình](ART-PROMPT.md) dùng khi tiếp tục sản xuất. Chưa có prefab, shader, cảnh Unity hay số FPS đo từ nhánh Pet.
