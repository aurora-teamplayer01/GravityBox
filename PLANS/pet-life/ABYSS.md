# COghe · Đèn vực sâu

> Lưu trữ thử nghiệm trước. Xem [COghe Lab](../../Docs/Verification/COghePetLife/Lab/README.md) để dùng bối cảnh và chuyển động hiện tại.

[Tranh và sơ đồ có thể kéo](../../Docs/ArtDirection/COghe/PetLife/2026-12-16/Abyss/review.html) · [GDD](../COGHE_PET_LIFE_GDD.md) · [Hệ hình thái](EVOLUTION.md) · [Kế hoạch thử](CHECKS.md)

Ngày 16/12/2026 · Pet Life · Đã chọn mỹ thuật A, 3D Dark Fantasy. Kết cấu dưới đây là phương án thử trong Unity. Các hình E1–E9 là tranh minh hoạ nội bộ. Chỉ hiện kết quả sau khi lột xác trong game.

**Bản Liquid ngày 16/12** · [Xem ba dạng co giãn và so với bản trước](../../Docs/Verification/COgheAbyssLiquid/review.html) · [Số đo trên Mac](../../Docs/Verification/COgheAbyssLiquid/README.md) · [Cách dựng](../../Studies/Abyss/README.md). Bản thử phòng nuôi dùng vị trí hạt thật cho cả thân, đầu và hàm. Có thêm tám điểm cho tua. [Bản thử đầu](../../Docs/Verification/COgheAbyss/review.html) được giữ để so sánh. Các mốc khác và phần luyện tập vẫn thuộc kế hoạch.

**Bản thử hiện tại · E7–E9** · [So hình theo từng họ](../../Docs/Verification/COgheAbyssCrown/review.html) · [Ngân sách hạt và tiêu chí đo](CHECKS.md#cơ-thể-hạt-trên-điện-thoại). Bảng này thay các mức thử cũ của phòng nuôi và bản so sánh hai lớp da. Giữ 32 hạt tương tác, tăng phần phụ có quán tính riêng ở ba kỳ cuối.

## 1. Hạt nào thật sự cần thêm?

Giữ 32 hạt chịu lực trong mọi kỳ. Chỉ chi có quán tính riêng mới cần thêm điểm. Ví dụ, khi thân ngừng lại mà giọt đèn ở đầu râu vẫn đung đưa, râu cần mô phỏng trễ. Đốm má chỉ cần đổi độ sáng. Khi ngoạm, các hạt hàm dịch chuyển cùng rãnh miệng.

| Kỳ | Lõi | Điểm phụ tối đa | Phần chuyển động độc lập |
|---|---:|---:|---|
| E0–E2 | 32 | 0 | Đầu và râu non theo thân |
| E3–E5 | 32 | 16 | Bốn chuỗi điểm phụ |
| E6 | 32 | 32 | Thêm gân vây và tua đáy |
| E7 | 32 | 40 | Bộ phận đặc trưng đầu tiên của từng họ |
| E8 | 32 | 48 | Lớp thứ hai định hình đường bao |
| E9 | 32 | 64 | Đủ bốn cặp phần phụ trưởng thành |

Hình thái ở trạng thái nghỉ trên sân giống phòng nuôi. Những chi mới có điểm neo gần hộp sọ, đường cong riêng cho từng họ, độ dài theo mức thiên về một hoặc hai chỉ số, độ cong và bề rộng theo mã nở. Khi kéo, các chi cụp, thu về đầu rồi biến mất trong dòng mực. Khi bám lại, chúng mọc ra từ vị trí đầu mới. Chỉ lõi đi qua cửa. Mẫu dựng da hay đỉnh tam giác không tính vào số hạt.

**Vì sao chưa tăng lõi?** [CohesiveOrganism](../../Assets/_Game/Venom/Runtime/CohesiveOrganism.cs) lấy đúng 32 điểm từ lưới 4×4×4 đã bỏ các điểm quá xa tâm. Mỗi tâm có Rigidbody, SphereCollider và khối lượng. Chỉ sửa hằng đếm sẽ để trống các phần tử và phá hợp đồng khối lượng. Riêng một vòng duyệt mọi cặp sẽ từ 496 lên 2.016 cặp nếu dùng 64 lõi. Tỷ lệ này chỉ nói về số phép so cặp, không dự đoán tổng thời gian khung hình.

**Độ mượt và số hạt là hai nút chỉnh riêng.** Bản thử cũ dùng lưới 48 × 32 ô cho thân, tương ứng 1.617 đỉnh có cả đường ráp. Mỗi đỉnh lấy ảnh hưởng từ 32 tâm. Một chuỗi bốn điểm và gốc đã có thể nội suy thành 17 vòng tiết diện. Đổi độ cong và chiều rộng theo chiều dài sẽ tạo ra tua tròn, gân vây hoặc mép tua xẻ. Tăng độ mịn lưới chỉ sau khi nhìn thấy cạnh gãy ở kích thước chơi. Không cần một hạt cho từng đỉnh, gân sáng hay chiếc răng.

## 2. Dựng đúng sinh vật trong tranh

1. **Thân và cổ.** Mười hạt trải trên bàn, sáu hạt ở cổ, mười sáu hạt ở đầu. Để các cụm hạt thay đổi khoảng cách và trượt khi kéo. Dựng một mặt mức chung theo trường mật độ. Mẫu phụ trên đường nối giúp giữ cổ liền khi bị kéo mảnh. Ép xuống để hạt dàn ngang thành vũng mực. Buông tay để lực nâng và liên kết đưa các phần về dáng nghỉ.
2. **Đầu và hàm hoa.** Lấy hướng mặt từ má, trán và mõm. Mắt hổ phách, đồng tử dọc và dấu má là sắc tố trên mặt chất lỏng. Khi ăn, hai cặp hạt hàm tách ra, rãnh sáng giữa các thùy hé rộng, răng hiện trên bề mặt. Tua tám điểm đưa táo đến miệng đúng một lần trong mỗi chu kỳ ăn. Bản phòng nuôi chỉ thử phản ứng, chưa cộng điểm no hay kinh nghiệm.
3. **Râu, vây và tua.** Ở E2, neo chuỗi tại vùng da theo toạ độ nghỉ. Tích phân vị trí điểm tự do, giới hạn độ dài đoạn, độ gập và mặt bàn. Thân mang gốc chi. Khi kéo râu hoặc tua có điểm mô phỏng trong phòng nuôi, cử chỉ cũng truyền một phần lực kéo về các hạt quanh gốc. Dùng một gân và sườn thân để căng mặt vây, từ E6 có gân thứ hai. Bán kính, nếp và độ xoè do bộ sinh chọn. E8 và E9 giữ cùng số điểm, khác đường cong nghỉ và tư thế. Cách giải theo vị trí tham khảo [Müller và cộng sự](https://matthias-research.github.io/pages/publications/posBasedDyn.pdf). Nếu độ cứng thay đổi quá nhiều theo bước tính, thử [XPBD](https://matthias-research.github.io/pages/publications/XPBD.pdf) riêng cho chi.
4. **Vật liệu.** Để thân đen xanh đặc, dùng ánh phản chiếu từ [cubemap nướng sẵn](https://docs.unity3d.com/6000.0/Documentation/Manual/RefProbeTypes.html), viền sáng xanh theo hướng nhìn và bóng tiếp xúc. Chỉ thử bán trong suốt ở mép màng. Gân vây, đèn và đốm má dùng một mặt nạ phát sáng bám toạ độ nghỉ trên da. Kiểm tra dữ liệu UV thật trước khi dùng, lớp lưới cũ chưa cấp đủ. Dùng một đèn chính, không cần đèn thời gian thực cho từng giọt hay lớp khúc xạ toàn thân. Đừng phụ thuộc vào bloom để nhận ra hai râu.
5. **Cảm xúc.** Khi chưa thân, nó dừng một nhịp trước khi chạm lại. Sau nhiều lần được chăm, chính nó rướn râu tìm tay. Lúc mệt, vây khép, mí hạ và nhịp đèn chậm lại. Khi cáu, đèn quét ngắn, đầu rụt và tua đẩy táo về. Đói hay no có tư thế riêng, tránh chỉ đổi màu. Cảm xúc không làm đổi lực trong bài tập.

## 3. Một ví dụ sinh trưởng thiên Linh hoạt và Sáng tạo

| Kỳ | Cấp · lịch mẫu | Nhìn từ xa | Điều mới người chơi làm được ở nhà |
|---|---|---|---|
| E0 | 1 · mới nở | Đế mực thấp, râu dài ngắn và dấu má | Chạm kính, nó in một chấm mực đối diện ngón tay |
| E1 | 3 · mục tiêu 10 phút đầu | Một mầm vây lệch bên quen | Búng bóng lại bằng mầm vây |
| E2 | 6 · ngày 3 | Xoè ngang như cá đuối | Quạt bóng lăn tới chủ |
| E3 | 11 · ngày 7 | Cổ dựng và hàm hoa dọc | Cuộn táo bằng nếp mực, gọi chủ bằng nhịp đèn |
| E4 | 17 · ngày 12 | Mép vây tách dải | Giăng võng hứng bóng khi vuốt |
| E5 | 25 · ngày 18 | Vây cuộn thành túi mang dấu đốm | Giấu bóng rồi nhả vào tay chủ |
| E6 | 34 · ngày 25 | Hai tua chân, vây có gân đỡ thứ hai | Tua đón bóng và chuyền sang mặt trống |
| E7 | 44 · ngày 35 | Nhánh cong đôi, gân và tua phối hợp | Gõ lại một đoạn nhịp quen thuộc |
| E8 | 56 · ngày 47 | Khép như áo choàng, mở khi hứng thú | Đánh thức bằng âm thanh đồ chơi quen khi đã ngủ đủ |
| E9 | 70 · ngày 60–80 | Vây mở thành vòm, dấu má lặp trên màng | Tự nối ba ký ức đã có, sau cùng chạm tay như ngày mới nở |

Lịch mẫu của [mô hình cân bằng](balance.cjs) dùng bốn lượt thắng mỗi ngày, hoặc ba lượt thắng để tới E9 khoảng ngày 80. Ngày chỉ để ước lượng. Mỗi lần vẫn cần đủ cấp, trạng thái, điểm tập, lượt thắng mới, Drops và tinh thạch theo GDD. Nếu người chơi không dùng trống, thay tiết mục bằng hành động quen thật đã lưu, chẳng hạn đỡ bóng rồi vỗ mặt nước theo nhịp vuốt. Tỷ lệ giữa các tranh mang tính minh hoạ. Mốc E3 dùng để đối chiếu dáng ăn táo, chưa chốt khớp với asset Unity.

## 4. Không để mọi người cùng nhận một con

Bộ sinh dùng 35% tỷ trọng tập suốt đời và 65% tỷ trọng trong kỳ, giữ bốn hướng chính, sáu hướng lai và một hướng cân bằng như [luật chọn hình](EVOLUTION.md). Mỗi hướng phân bố lại cùng ngân sách chuỗi. Mỗi lần giữ ít nhất một đường biên cũ và dấu mặt. Hai khối phụ chính là giới hạn bố cục, nhiều gân có thể cùng đỡ một khối.

- **Mạnh.** Gân trước dày lên thành hai tấm mang đỡ lực, hàm bè, cú hất bóng ngắn và mạnh. Ánh san hô ở mép.
- **Linh hoạt.** Gân kéo ra xa thành vây lướt, hai tua quét về sau, đón bóng cao. Ánh ngọc lam.
- **Sáng tạo.** Gân chuyển thành dải quấn, tết võng hay tạo hình bằng đầu tua. Ánh tím lan.
- **Bền.** Gân vòng sát quanh thân đỡ mai mềm nhiều nếp, khép bảo vệ bóng. Ánh hổ phách.

Nắng và nghỉ dịch sắc ấm/lạnh, nhuộm chỉ đổi lớp màu. Cách chủ thường chuyền bóng, bôi xà phòng hoặc đưa thức ăn tạo độ lệch, nếp gập hoặc cách tiếp nhận riêng. Khoá nở và cấu trúc đã chốt được lưu offline. Không tính lại khi giảm chi tiết. Không hứa mọi cá thể đều khác tuyệt đối. Không dùng màu hay hạt phụ để xác lập lợi thế trong bài tập.

## 5. Bằng chứng và phần cần kiểm chứng

- [Particle Lab ở main, mã 8223e30e](https://github.com/aurora-teamplayer01/GravityBox/tree/8223e30e9354100915e439121fa9e1d95ab98720/Docs/Verification/ComicParticleLab) là bản thử Comic cũ. Mac M5, Metal, cửa sổ 450 × 800, giới hạn 60 FPS, 120 khung làm nóng và 400 mẫu mỗi mức. 32/48/64 điểm đạt lần lượt 59,83 / 59,57 / 59,80 FPS trung bình. P95 là 16,86 / 17,28 / 16,97 ms. Hình học khác nhau, đo cả chờ khung. Chưa thể so tốc độ solver từ ba số trung bình.
- [Mã bản thử](https://github.com/aurora-teamplayer01/GravityBox/tree/8223e30e9354100915e439121fa9e1d95ab98720/Assets/ComicPet) gồm ParticleBody, ParticleMantle, EvolutionFronds, InkShapes. Nút đổi hình chỉ có chỉ số 0, 1, 2. Khi port, ánh xạ mức chi riêng với E0–9. Trong Gym mẫu cũ, ẩn nhánh vẫn để lực hồi đọc mã và bậc. Phải tách tham số Home khỏi phần tập trước khi dùng lại. Chuỗi thử chưa tự va với nhau. Bản [đầu quái vật trên iPhone](../../Docs/Verification/COgheMonsterHead/iPhone/README.md) là bài đo độc lập, không gộp kết quả.
- **So sánh trong bản Liquid.** Cả hai cấu hình giữ 32 hạt chịu lực và 8 điểm tua. Dùng B để so sánh E3 ở 40 và 56 điểm, E9 ở 56 và 72 điểm. Số điểm này tính cả chi phụ. Không đổi cấu hình khi đang giữ chuột. [Kết quả và cách đo](../../Docs/Verification/COgheAbyssLiquid/README.md).
- **Hồi quy.** Mỗi hình thái chạy cùng chuỗi điều khiển và lịch tick với cùng profile. So sánh lực, khối lượng, số hạt qua khe và kết quả. Kiểm tra nếp vây khi ép, mắt không bị che, răng không xuyên, râu không giật, điểm neo sau khi thả và tải lại đúng dáng. Thử 20 phút mỗi cấu hình trên OPPO, iPhone và tablet. Theo dõi CPU/GPU, P95, P99, GC và nhiệt theo [CHECKS](CHECKS.md). Chưa có số đo cho Đèn vực sâu.
- **Công cụ xem.** Trang duyệt dùng sơ đồ 2D, tạo đủ 32 tâm bằng phép lọc lưới của mã gốc, chiếu lệch để thấy chiều sâu. Các đường nối lõi biểu diễn điểm kề trong lưới nghỉ. Chúng không phải snapshot liên kết động. Điểm phụ mô phỏng quán tính đơn giản. Khớp rỗng không tính thành hạt, màng chỉ minh hoạ nhịp giữa hai gân. Không lấy mô hình này làm phép đo Unity.

## Bản thử 11 hình thể · 16/12/2026

[Ảnh Unity và bài thử đoán môn](../../Docs/Verification/COgheAbyssSpecies/review.html) · [Nhật ký và cách thử](../../Docs/Verification/COgheAbyssSpecies/README.md)

Bản thử đặt tư thế, cấu trúc trụ đỡ, đầu và cách mọc chi theo họ trước khi biến thiên theo mã nở. Hướng Mạnh có vai và hai tay chống, Linh hoạt có cổ uốn và cánh lướt, Sáng tạo có mắt đơn và các chùm tua, Bền có bốn chân thấp và mai nổi. Sáu kiểu lai có cấu trúc riêng. Giữ tỷ trọng 65% kỳ tập gần nhất và 35% toàn bộ quá trình. Hình thể tiếp tục thay đổi tới mức 80% điểm môn chính với luật cộng 4 điểm chính, 1 điểm phụ. Xem trước MIX chỉ phục vụ bản thử. Trò chơi nuôi thú vẫn giữ bí mật về hình thể trước khi tiến hóa. Chưa chốt mỹ thuật phát hành.
