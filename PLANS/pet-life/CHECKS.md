# COghe · Chứng cứ, rủi ro và thứ tự làm

[Kết quả macOS và Android của bản chơi Pet Life](../../Docs/Verification/COghePetLife/README.md) · [Xem album thử nghiệm](../../Docs/Verification/COghePetLife/review.html)

[Thiết kế game](../COGHE_PET_LIFE_GDD.md) · [Cơ thể và ký ức](EVOLUTION.md)

**Ngày 16/12/2026.** Mục 1–2 ghi kết quả thử quy tắc bằng Node và dẫn đến bản thử hình dáng riêng trong Unity. Thời lượng nuôi là dự tính. Game đang phát hành và dữ liệu của nó được giữ nguyên.

## 1. Bảng cân bằng chạy lại được

Từ gốc repository, dùng Node 18 trở lên. Hai tệp không yêu cầu npm hay kết nối mạng.

```sh
node PLANS/pet-life/balance.cjs
node PLANS/pet-life/genome.cjs
```

**Phiên đầu.** [Xem ảnh và kết quả](../../Docs/Verification/COghePetLife/FirstContact/review.html). Giả định 4 giây mở game, 17 giây phim, chào và chuyển phòng đầu, 7 giây đọc mỗi quyết định, 3 giây cho mỗi thao tác. S1/S5/S6 có 1/4/1 cú kéo, 2/12/4 giây chuyển động và 2 giây chuyển tiếp mỗi phòng. Sau E1 dùng 45 giây mỗi bài. Cộng 8 giây sửa một lần hụt ở S5, S6 và hai bài sau E1, 8 giây ngoài tia nắng. Tính đủ hai hoạt cảnh, giữ nhận thưởng và thử trống. Đây là thời gian mô phỏng tính từ khi mở ứng dụng.

| Trường hợp | E1 | E2 |
|---|---:|---:|
| Theo gợi ý | 4:15 | 8:20 |
| Tự chọn hai bài sau E1 | 4:15 | 9:00 |
| Vào phòng 4 trước khi lột xác | 5:30 | 9:35 |
| Chơi lại S5 | 5:10 | 9:15 |
| Chơi chậm, hai lần hụt mỗi bài | 5:42 | 11:27 |

**Kiểm tra mở game.** Dùng `bash Tools/Tests/PetPlayer.sh cinema` để xem trọn đoạn phim ở hai tỷ lệ, thử Skip khi đưa tay đến ống, khi thả giọt và thử giảm chuyển động. Kiểm tra không có cú kéo hay lần phóng ngoài ý muốn sau khi chuyển cảnh. Chạy `bash Tools/Tests/PetGlassIntro.sh` cho lưu, từ chối hành động sai thứ tự, ghi lỗi, khởi động lại và quyền vào S13. Trên macOS sau khi build, chạy `bash Tools/Tests/PetPlayer.sh intro` và `bash Tools/Tests/PetPlayer.sh intro-tablet` để kiểm tra bằng chạm, kéo và thả trên hồ sơ mới. Tệp `first-steps` giữ đường kiểm tra cho hồ sơ cũ. Sau khi tốt nghiệp, kiểm tra hạng riêng của S1/S5/S6 và xác nhận rằng chi phí phòng 4 chỉ bắt đầu ở lần phóng hợp lệ đầu tiên.

**Đo với người mới.** Ghi thời điểm mở game, hết mỗi hoạt cảnh, số lượt và bước dừng lâu nhất. Tính cả người dừng trước E2 khi báo tỷ lệ đạt trong 10 phút. Hỏi người chơi bé đã thay đổi thế nào và họ muốn thử món nào. Phân biệt khó hiểu cách điều khiển với việc thích ở lại chơi trống. Chỉ điều chỉnh nhịp dựa trên nguyên nhân.

[Mô hình tiến trình](balance.cjs) gộp ba phòng mở đầu thành một lượt tập và giả định chăm trước mỗi cụm tối đa hai lượt, phân bố cụm đều trong ngày. Nếu có thanh dưới 75 thì dùng táo, tắm, nắng và bóng đến ít nhất 75. Khi đủ số lượt mới mà sức khoẻ dưới 60, chăm lại. Không dùng quảng cáo, không mua thức ăn, không dùng giấc thường trong các lịch cơ sở. Bốn môn luân phiên, +1 cho môn phụ yếu nhất. Tiến hoá ngay khi đủ. Mỗi lần thất bại trong mô hình là **bỏ cả lượt tính phí**. Hụt rồi Retry và thắng vẫn là một lượt thành công. Giờ tiêu trong phòng và bài tập coi là nhỏ so với khoảng giữa hai phiên. Lịch 1 lượt/ngày vẫn làm 2 lượt trong ngày đầu.

| Lịch | E1 | E2 | E3 | E4 | E5 | E6 | E7 | E8 | E9 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 lượt/ngày sau buổi đầu | 1 | 2 | 9 | 23 | 45 | 77 | 121 | 180 | 259 |
| 2 lượt/ngày | 1 | 2 | 5 | 12 | 23 | 39 | 61 | 91 | 130 |
| 3 lượt/ngày | 1 | 1 | 4 | 8 | 16 | 26 | 41 | 61 | 87 |
| 4 lượt/ngày | 1 | 1 | 3 | 6 | 12 | 20 | 31 | 46 | 65 |
| 6 lượt/ngày | 1 | 1 | 3 | 5 | 9 | 14 | 22 | 32 | 45 |
| 8 lượt/ngày | 1 | 1 | 2 | 5 | 8 | 13 | 18 | 26 | 38 |
| 4 lượt/ngày, mỗi lượt thứ tư bỏ dở | 1 | 1 | 4 | 8 | 16 | 26 | 41 | 61 | 87 |
| 4 lượt/ngày, chỉ chọn Linh hoạt và bù yếu | 1 | 1 | 3 | 6 | 12 | 20 | 31 | 46 | 65 |
| 4 lượt/ngày, chi ngay 2/5 Drops | 1 | 1 | 3 | 6 | 12 | 20 | 31 | 46 | 65 |
| 4 lượt/ngày, chi 3/5 Drops, lấy cả quỹ | 1 | 2 | 4 | 9 | 18 | 30 | 46 | 68 | 98 |

**Nhịp nuôi.** Đường chuẩn 260 lượt thắng cho E9 ở ngày 65–87 nếu thắng 3–4 lượt/ngày. Hai lượt mỗi ngày kéo dài tới ngày 130. Các mốc ngày đến từ mô phỏng trên hồ sơ mới. Cần quan sát thêm thời gian nuôi thực tế. Với lịch dày, giới hạn XP trong 24 giờ cũng ảnh hưởng tới ngày đủ điều kiện.

**Kiểm tra chi phí.** [Chín mốc](../COGHE_PET_LIFE_GDD.md#4-tiến-hoá-và-kinh-tế) cần lần lượt 1, 2, 7, 14, 22, 32, 44, 59 và 79 lượt thắng trong kỳ. Với mỗi mốc, số lượt mới bằng số tinh thạch cần chi. Drops cần chi bằng ba lần con số đó. 260 lượt cấp 1.300 điểm tập, 1.300 Drops và 260 tinh thạch. Sau khi trừ 780 Drops và 260 tinh thạch, còn 520 Drops nếu chưa mua gì. Mốc E9 còn yêu cầu mỗi môn đạt ít nhất 65 điểm, Lv70 và bốn thanh từ 60 trở lên.

**Ca cố tình làm hỏng.** Cố định mọi điểm phụ của Linh hoạt vào Sáng tạo thì hai môn còn lại dừng ở 1 điểm từ buổi đầu, sau 365 ngày vẫn E2. Bù môn thấp nhất, cùng lịch qua E9 ngày 65. Chi 2 trong 5 Drops mỗi lượt vẫn đủ quỹ cho chín kỳ. Chi 3 trong 5 Drops và dùng cả phần để dành kéo dài tới ngày 98.

**Kiểm tra biên có trong script.** Mốc No 24/25, Năng lượng 11/12, thua không thưởng, giới hạn 80 XP trong 24 giờ, không nhảy hai kỳ liền, không cấp tinh thạch sau E9. Đánh thức trước hạn, hoàn tất khi đã đóng app, callback lặp và callback của giấc trước tới giấc sau. Vắng 71 giờ và 72 giờ, đủ thời gian nhưng thanh chưa cạn, quay lại phút 59 hoặc 60, quay lại trễ bảy ngày, chặn quảng cáo trong phục hồi. Tình huống thực tế của mô hình ở phiên hai còn Vui 18, chơi xong mới đạt 58 nên phải cho vuốt miễn phí lên 78. Script gộp các cử chỉ vào một thao tác giả lập. Chưa xác thực chạm, SDK quảng cáo, đồng hồ hệ điều hành hoặc phục hồi file thật.

## 2. Độ đa dạng có thể và chưa thể chứng minh

[Thử quy tắc sinh dáng](genome.cjs) kiểm tra bốn hệ thuần, sáu cặp lai, cân bằng, các biên 1.000 / 1.400 / 2.800, đổi nắng và kiểu đón bóng mà vẫn giữ cùng trọng số. Với hai lượt đầu, bốn môn cho 16 thứ tự. Bốn thứ tự trùng môn thành bốn hệ thuần, 12 thứ tự khác môn ra cả sáu cặp lai. Chơi thêm đủ bốn môn trước khi chốt E1 có thể ra cân bằng.

Giữ nguyên hồ sơ E4 Dơi lụa trong phụ lục và thay 10.000 khoá nở từ 0 đến 9.999 dạng hex đủ 128 bit. Khi chỉ đếm tỷ lệ thân, râu, đuôi và mép chi, có 400 tổ hợp, nhóm đông nhất 38. Khi thêm góc xoè, lệch bên và độ cong đuôi, có **9.995 bộ thông số**. Không đếm khoá nở, đốm má, màu hay tên. Có năm lượt trùng khi chỉ xét các thông số trên. Kết quả này chưa cho biết người chơi nhận ra được bao nhiêu cá thể.

Đây là phép đo **dữ liệu** của mô hình gen. Script chưa xét lựa chọn khung thân, tư thế và nhóm bộ phận trong [PetAnatomy](../../Studies/AbyssPlay/Assets/PetAnatomy.cs). Hai bộ gen khác nhau vẫn có thể cho đường bao rất gần nhau. Kiểm tra kết quả bằng cả [luật sinh dáng trong bản Lab](EVOLUTION.md#một-cá-thể-đi-suốt-chín-lần) và ảnh chụp trong game ở cùng góc nhìn.

**Đối chứng lịch sử.** [Abyss Evolution](../../Docs/Verification/COgheAbyssEvolution/README.md) từng dựng E0–E9. Trong 10.000 cá thể E9 cùng lịch nuôi, bản đó có 10.000 bộ bóng hai góc phân biệt được ở cấp điểm ảnh và 15 cặp rất gần trong 495.000 cặp lấy mẫu. [Hình đối chiếu](../../Docs/Verification/COgheAbyssEvolution/review.html) thuộc bản Abyss cũ. Cần đo lại mức người chơi nhận ra từng bé sau khi thêm các bộ phận trong phòng thí nghiệm.

### Kiểm tra luật và hình ảnh trong COghe Lab

Từ thư mục gốc, chạy bộ kiểm tra C# với Mono. Các lệnh lấy ảnh cần bản macOS vừa dựng và FFmpeg để chụp các dáng thực trong Unity.

```sh
bash Tools/Tests/PetLife.sh
bash Tools/Tests/PetPlayer.sh forms
python3 Tools/Tests/PetGallery.py
python3 Tools/Tests/PetSilhouettes.py --strict --out Docs/Verification/COghePetLife/Lab
```

- [Kiểm tra dữ liệu](../../Tools/Tests/PetLife.cs) lặp lại cùng một lịch tập cho 96 khoá nở ở mỗi họ trong 11 họ. Tách riêng 512 lịch sử có thay đổi điểm và cách chăm. Cả hai tập kiểm tra xem khung E1 có được giữ, tầm vươn có tăng và bậc của từng nhóm đã mọc có bị giảm. Bộ 512 lịch sử còn đối chiếu từng kỳ với kết quả dựng lại từ chuỗi gen đã lưu. Đây là dữ liệu mô phỏng để thử luật hình thể, có thể dùng các mức điểm chưa đủ mở khoá trong game.
- [Bốn dãy trưởng thành](../../Docs/Verification/COghePetLife/Lab/lineages.jpg) gồm 40 ảnh. Mỗi hàng là một bé từ E0 tới E9, lần lượt thiên về Mạnh, Linh hoạt, Sáng tạo và Bền. [30 dáng E9](../../Docs/Verification/COghePetLife/Lab/kin.jpg) dùng sáu khoá nở cho mỗi môn trong bốn hàng đầu và sáu cặp môn ở hàng cuối. [Kịch bản chụp](../../Studies/PetLife/Assets/LifeProof.cs) đặt sẵn điểm và điều kiện lột xác. Các ảnh cho phép so đường nét, chưa chứng minh người thật nhận ra thú của mình.

- [So bóng E9 và đo độ lớn qua từng kỳ](../../Docs/Verification/COghePetLife/Lab/README.md#so-sánh-các-cá-thể). Kiểm tra tự động đánh dấu cặp nào có IoU trên 0,93 sau khi căn chỉnh, kỳ giảm hơn 3% diện tích hoặc hàng có dáng lớn nhất trước E9. Nên xem thêm ảnh gốc và thử nhận diện với người chơi.
- Trong Album, mở chân dung bằng biểu tượng máy ảnh. Thử trên hồ sơ E1 đang xem E0. Vuốt để xoay, chạm để trở về trang E0. Ảnh chỉ dựa vào các trang đã mở tới E0. Kiểm tra kỳ thật và ví giữ nguyên.

### Ca cần kiểm tra riêng cho COghe Lab

- **Không bỏ qua kỳ.** Ở E8 có đủ cấp, sức khoẻ, điểm, Drops và tinh thạch nhưng mới thắng 78 lượt trong kỳ thì phải tiếp tục tập. Lượt 79 chỉ mở nút khi cũng đủ các ngưỡng còn lại. Lặp lại khi thiếu một tinh thạch, 1 Drop, một điểm sàn hoặc có một thanh ở 59.
- **Hồ sơ cũ.** Mở hồ sơ Pet Life đã đạt E7, E8 hoặc E9 theo bảng trước. So sánh kỳ, XP, điểm từng môn, lượt thắng trong kỳ, số dư và gen album. Không đòi trả bù cho kỳ đã qua. Hồ sơ vừa lên E8 theo ngưỡng cũ 930 điểm tập vẫn cần thêm 74 lượt để đủ 1.300 điểm, dù đã đủ số lượt tối thiểu của kỳ sau lượt thứ 66. Thử mở lại khi tắt mạng. Với E9, chơi tiếp vẫn có điểm và Drops, dừng nhận tinh thạch.
- **Nhìn ra bước trưởng thành.** Với từng bé, xếp E0–E9 thành một hàng ở góc trước và một hàng ở góc nghiêng, cùng cỡ khung hình. Đối chiếu từng cặp kế tiếp. Nét nhú ở E2 phải còn nhận ra được ở E5 và E8. Khi có thêm nét phụ ở E6, nhìn rõ nét chính. So riêng hai dáng E8 và E9 ở cả bé có chi phụ và bé dồn khối vào vai, mai hay càng. Nếu người thử chỉ nhận ra đổi màu, thêm mắt hoặc tăng cỡ toàn ảnh thì cần chỉnh lại đường nét.
- **Cùng môn, khác cá thể.** Giữ nguyên lịch nuôi, chỉ thay khoá nở. So các bé cùng màu ở E9 theo chiều cao đầu, độ nghiêng cổ, độ rộng đế, tư thế và vùng mọc chi. Lặp với từng môn, cặp lai và họ cân bằng. Sau đó giữ một khoá nở, đổi môn và cách chăm để kiểm tra ảnh hưởng của từng lựa chọn. Chọn mẫu trước khi xem kết quả và ghi lại cả những cặp khó phân biệt.
- **Không ép mọc đủ chi.** Đối chiếu hình chụp với dữ liệu của cùng trang album. Trong năm nhóm xúc tu, gạc, mang, vây lưng và gai mềm, mỗi dáng có tối đa hai nhóm. Tìm các ca E9 có 0, 1 và 2 nhóm. Kiểm tra riêng dáng không có xúc tu, dáng không có vây và dáng nhấn vào chính thân. Râu và đuôi phải theo từng cá thể. Đổi qua lại giữa các trang để tìm phần chi còn sót từ hình trước.
- **Ánh nhìn.** Dựng cả E9 một mắt, hai mắt và từng cụm 3–5 mắt. Đối chiếu số mắt thật khi mở hết, không dùng số mắt phụ làm tổng. Kiểm tra hướng nhìn, chớp mắt, ngủ, vuốt, kéo và chui khe. Không để gạc, mang hay vây che nét mặt.
- **Tái dựng ký ức.** Khi đổi bản, giữ nguyên gen và điểm đã chốt. Dáng cũ có thể đổi khi dựng bằng luật tạo hình mới. Trong cùng bản, cùng trang album phải giữ nguyên khung thân, chi, mắt và tỷ lệ khi xem lại, mở lại ngoại tuyến, đổi màu hoặc đổi mức chi tiết hiển thị. Từ E9 lật về E5 để kiểm tra nét phụ chưa mọc. Mở lại E9 rồi quay về E1 để kiểm tra chưa lộ nét chính của E2.
- **Một lần trừ phí.** Thử nhả nút trước một giây, bỏ qua khi vỏ còn nguyên, khi trứng rung, ngay lúc vỡ và khi mực đang vươn lên. Kiểm tra thoát app giữa chừng, xem lại nhiều lần từ album và bật giảm chuyển động. Không để sót vỏ trứng, âm thanh hay hiệu ứng khi về nhà. Đối chiếu một lần trừ phí và một trang mới sau khi lưu thành công.

## 3. Bản nền có gì, dùng ra sao

| Nguồn | Có sẵn | Cách khai thác trong Pet |
|---|---|---|
| [HomeItems](../../Assets/_Game/Venom/Runtime/Home/COgheHomeItems.cs), [Toys](../../Assets/_Game/Venom/Runtime/Home/COgheToys.cs), [Snacks](../../Assets/_Game/Venom/Runtime/Home/COgheSnacks.cs) | 14 đồ vật, 5 đồ chơi từ bài Hiểu COghe, 5 món tính Drops | Dùng lại hình, tiếng và phản ứng. Tạo bảng mở riêng theo Lv chăm. Giường và bóng dùng từ đầu. Đồ ăn tăng No. Tách táo mới khỏi bi thép cũ |
| [HomeRoom](../../Assets/_Game/Venom/Runtime/Home/COgheHomeRoom.cs), [tính cách](../../Docs/Personality/COghe/README.md) | Một phòng, nhìn theo, mắt, nặn hình, tương tác | Làm năm bối cảnh 3D có điểm neo dụng cụ. Một thân sống xuyên phòng. Ngắt hoạt ảnh chờ khi chạm. Dùng [Hiểu COghe](../../Assets/_Game/Venom/Runtime/Home/COgheBonus.cs) như lời mời |
| [Energy](../../Assets/_Game/Venom/Runtime/Home/COgheEnergy.cs), [UI](../../Assets/_Game/Venom/Runtime/Product/COgheProductUI.cs), [chi phí lúc thắng](../../Assets/_Game/Venom/Runtime/Product/COgheProductUI.Shop.cs) | Bản cũ dùng chung no và năng lượng, trừ sau khi thắng, Home có khóa | Tạo điểm vào Pet riêng, không phụ thuộc Boss. Chặn việc trừ hai lần, khóa đồ chơi khi đói và dừng đi bộ theo cơ chế cũ. Không dùng catalog Spatial cho Pet |
| [Shop](../../Assets/_Game/Venom/Runtime/Shop/COgheShop.cs) và [save](../../Assets/_Game/Venom/Runtime/VenomCampaignSave.cs) | Tiến độ và đồ cũ lưu theo ID, ba thẻ cũ | Mô hình mới dùng khoá riêng, không tái sử dụng ba điểm thẻ làm bốn môn. Không ghi đè save game cũ |
| [Quyền riêng tư](../../Assets/_Game/Venom/Runtime/Shop/COghePrivacy.cs), [Ads](../../Assets/_Game/Venom/Runtime/Shop/COgheAds.cs), [quyền lợi](../../Assets/_Game/Venom/Runtime/Shop/COgheEntitlements.cs) | Kiểm tra quyền theo nhóm tuổi, consent, quảng cáo có sẵn và Plus | Không bật SDK mới. Giữ giới hạn cũ, gồm 9–12 không xem quảng cáo toàn màn hình, tuổi chưa rõ không quảng cáo. Nếu dùng Plus thì nhận thưởng tức thì theo quyền đã có. Không chuyển SKU hay xác nhận quyền mua chéo giữa hai app |
| [Lõi 32 hạt](../../Assets/_Game/Venom/Runtime/CohesiveOrganism.cs) | Có ở nền phát hành, trùng bản main đã kiểm tra | Giữ nguyên hợp đồng lực, số hạt và bộ giải của sân tập. Thử lớp chi phụ riêng ở nhà |
| [Comic Particle Lab](https://github.com/aurora-teamplayer01/GravityBox/tree/8223e30e9354100915e439121fa9e1d95ab98720/Docs/Verification/ComicParticleLab), [Slime](https://github.com/aurora-teamplayer01/GravityBox/tree/8223e30e9354100915e439121fa9e1d95ab98720/Docs/Verification/COgheSlimeProduct) | Nguyên mẫu riêng trên main, chưa nằm trong nền phát hành | Nhập có chọn lọc kèm dependency và test. Không kéo cả main hay đổi luồng phát hành. Viết bộ chọn riêng theo ID ổn định thay vì yêu cầu cả 20 scene |

**Ranh giới sản phẩm.** Khi dựng bản thử cài song song, dùng định danh thử riêng, lưu riêng, quảng cáo giả và chỉ tài sản dùng được. Chưa đổi bundle, SKU hay tên chính thức. Không suy ra rằng cần chuyển dữ liệu giữa hai app. Nếu sau này chọn cập nhật app cũ, phải lập kế hoạch chuyển đổi có bản sao và kiểm chứng giữ đồ cùng quyền mua.

### Cơ thể hạt trên điện thoại

Bảng dưới ghi **ngân sách tối đa** khi hiện đủ chi trong phòng thí nghiệm. Các bé có vây lưng có thể nhú cặp vây đầu từ E2. Mỗi cặp dùng tám hạt. Bé chỉ có vai và giáp vẫn trưởng thành trọn vẹn dù dùng ít hạt hơn. [Phép đo iPhone trước khi thay luật sinh dáng](../../Docs/Verification/COghePetLife/iPhone/README.md) là mốc tham khảo. Cần đo lại các dáng có khối thân lớn, có một nét trội và có hai nhóm chi phối hợp, cả khi nghỉ và khi phá vỏ.

Lõi 32 hạt liên kết đàn hồi ở 120 Hz quyết định khối lượng và hình dạng. Lớp da dựng lại từ hạt, có thể dùng lưới động để GPU vẽ. Không yêu cầu làm một mẫu 3D cố định cho mỗi biến thể. Hạt phụ tạo độ quán tính cho chi, không tăng số hạt phải lọt qua cửa. Trong [COghe Lab](../../Docs/Verification/COghePetLife/Lab/README.md), thân mực sẫm phản chiếu các dải đèn giả lập trong shader. Dùng bóng tiếp xúc, giữ hậu cảnh đủ dịu để đọc được mắt, hàm và các tua. Cần đo lại trên điện thoại với bối cảnh mới. Đọc [quy tắc hình ảnh](../../Docs/ArtDirection/COghe/STYLE_RULES.md) và [quy tắc level](../../Docs/COGHE_LEVEL_DESIGN_RULES.md) trước khi sửa gameplay.

| Mốc | Hạt lõi | Hạt phụ ở [Fronds](../../Studies/Abyss/Assets/Abyss/Fronds.cs) | Hạt vây tối đa ở [ApexPlumes](../../Studies/AbyssPlay/Assets/ApexPlumes.cs) | Tổng tối đa |
|---|---:|---:|---:|---:|
| E0–E1 | 32 | 0 | 0 | 32 |
| E2 | 32 | 0 | 8 | 40 |
| E3–E4 | 32 | 16 | 8 | 56 |
| E5 | 32 | 16 | 16 | 64 |
| E6–E7 | 32 | 32 | 16 | 80 |
| E8 | 32 | 32 | 24 | 88 |
| E9 | 32 | 32 | 32 | 96 |

[Bản thử giới hạn 96 hạt](../../Docs/Verification/COgheAbyssCrown/README.md) thay trần thử 64 của bản 11 hình thể trước đó. Dùng chung cho Home và dáng nghỉ trên sân tập. Khi ở dạng lỏng hoàn toàn, chỉ cần dựng theo 32 hạt lõi. Hạt phụ gắn theo chuỗi một chiều. Không đưa chúng vào bộ giải va chạm hay bộ đếm thoát, không dùng chúng làm điều kiện điều khiển. Số hạt loại trừ gốc neo, các mẫu mật độ dựng da và đỉnh lưới. Hình thái đã lưu phải giữ được giữa các máy.

Mục tiêu nghiệm thu cho từng máy là p95 ≤20 ms ở 60 FPS, ≤35 ms ở 30 FPS. Thử 20 phút ở cùng mã nở, cùng chuỗi thao tác, ghi nhiệt độ, độ phân giải, FPS, p50/p95/p99, GC, bộ nhớ, chi phí lúc bắt đầu kéo, đổi phòng và E9. Kiểm tra riêng iPhone, OPPO và tablet. Lượt ngắn chỉ để kiểm tra hướng tối ưu. Khi bị trễ kéo dài, ưu tiên giảm chi tiết lưới, giữ đúng số chi, màu và đường bao. Chỉ đổi mức khi nghỉ. Kiểm tra giải lại ở cả hai tốc độ.

### Dữ liệu và giao dịch

- Một bản ghi phiên bản mới gồm khoá nở, Lv/XP, bốn thanh và số dư XP, dấu thời gian nhận XP, lần chăm cuối, mã giấc, phiên phục hồi, mốc hẹn, tiến độ tắm, điểm bốn môn, điểm lần chốt trước, lượt có thưởng, món sở hữu, ví, quỹ, album và mực phủ.
- Lưu gen đã chốt, phiên bản công thức, họ, điểm tập và ký ức từng kỳ. Nối các trang theo thứ tự để khôi phục khung và mắt từ E1, nét chính từ E2 và nét phụ nếu có từ E6. Mỗi trang chỉ dựa vào chính nó và những kỳ trước. Không cần ghi hình liên tục trong nền.
- ID duy nhất cho lần chăm, lượt tập, giấc ngủ và lần lột xác. Tạo bản ghi mới, kiểm tính hợp lệ, ghi tạm, thay nguyên tử và giữ bản gần nhất còn đọc được. Không ghi dở giữa trừ phí và thêm dáng. Nếu app tắt sau ghi, mở lại ở bước diễn hoặc bỏ qua. Không phát lại phần thưởng từ album.
- Đồng hồ UTC cho thời gian rời game, đồng hồ liên tục khi đang mở. Không cộng hai lần khi ứng dụng trở lại. Lùi giờ không hồi hay trừ ngược. Cú nhảy giờ bất thường cần thử riêng, ưu tiên giữ cá thể và tránh phạt nhầm. Không dùng mã quảng cáo, tuổi hoặc IP để tạo thú. Bảo vệ file cục bộ và thử khôi phục trước khi hứa chuyển máy. Xóa app vẫn là rủi ro nếu chỉ có save trên thiết bị.

## 4. Thứ tự thực hiện và các câu hỏi nghiệm thu

Các bước A–E là lộ trình kiểm chứng ban đầu. Bản thử hiện có đủ chín lần tiến hoá và bảy bài kéo thả Slime. Việc có tính năng trong bản thử chưa đủ để kết luận người chơi mới nhận ra từng dáng hay nuôi tới E9 đúng nhịp.

| Bước | Bàn giao | Điều phải chứng minh để đi tiếp |
|---|---|---|
| A · Một bé có trí nhớ | Home, thân 32, táo, kéo và bóng. Lưu hướng, độ cao và nhịp | Đóng/mở vẫn nhận ra đúng cá thể. Râu, mắt, da theo thân, không xuyên hoặc rung |
| B · Một buổi đầu | Bốn thanh, các phòng, bốn trò gốc, E1 và album | Người mới đạt E1 trong 5 phút và E2 trong 10 phút tính từ đầu. Không cần quảng cáo, tiền thật hay kết nối mạng. Thu đủ 10 đường đơn/lai và ca cân bằng |
| C · Nuôi thử một tuần | E2–E3, trống, kèn, S5/S6/S13, hai phiên hồi sức. Có hồ sơ thử riêng cho các ngày xa | Về muộn vẫn cứu được, không mất XP. Môn chuyên không kẹt, thử được cả chăm chủ động và ngủ qua đêm |
| D · Thử sức tạo hình | Một tuyến E0–E9 mẫu, bộ so bóng, toàn bộ cấu hình hạt, kiểm tra bốn bài Slime với mọi dáng | Cùng một họ vẫn phải trưởng thành rõ qua từng kỳ. Chi gập khi vào khe. Không thay kết quả bài tập hoặc chi phí theo loại máy |
| E · Mở rộng có kiểm soát | Các tuyến còn lại, 3 bài Slime bổ sung, trò mới, kho đồ và album hoàn chỉnh | Có dữ liệu dùng thử, không còn lỗi mất save, chi trùng, đường cụt hoặc yêu cầu xem ads để chơi. Chốt các quyết định thương mại riêng |

**Buổi thử nhỏ đề nghị.** 12 người mới, chia 6 cặp. Một nửa cùng môn nhưng khác cách chăm, nửa còn lại cùng giống và khác môn. Không gợi ý mục tiêu hình thể. Ghi nhận có thể tự chạm đúng hoạt động trong 30 giây, thời gian tới E1, số người tự quay về thử món đồ cũ. Mục tiêu ban đầu ≥9/12 đạt E1 trong 10 phút và ≥8/12 tự thử đồ cũ. Sau một ngày, cho chọn bé của mình trong bốn bóng cùng họ, không mũ hay màu. Mục tiêu ≥9/12 nhận đúng. Mẫu nhỏ chỉ để tìm chỗ hỏng. Khi có trẻ tham gia, dùng buổi thử có người giám hộ và quan sát chủ động, không bật thêm theo dõi.

**Kiểm thử trước khi mở rộng.** Với mỗi kỳ và họ, dựng cả góc trước và 3/4 ở 96 px trên tối thiểu 10.000 mẫu phân tầng. Bỏ màu, đạo cụ và FX. Đánh dấu cặp có giao trên hợp của hai bóng >0,93 ở cả hai góc để xem lại. Test kéo hết biên, chui, bẹt, ăn, đội mũ, giũ sau tắm, hai kiểu ngủ và phục hồi giữa tương tác. Khi tạo màn thật dùng [mẫu hồ sơ](../../Docs/LevelDesign/COghe/LEVEL_TEMPLATE.md), đường giải từ input, kiểm tra đi lạc, thử lại và chạy 30/60 FPS. Tài liệu này chưa tạo thêm màn Unity.

**Các ca phải phá thử.** Mất điện lúc ăn món trả phí, khi nhận thưởng cùng lúc nền app, ở khung cuối lột xác và lúc xem lại album. Giấc A nhận callback khi giấc B đang chạy. No 89 so với 90. Mở lại sau hàng tuần lúc còn ở bước lau khăn. Vui 0 và không sở hữu đồ chơi trả phí. Người chơi từ chối mọi quyền tùy chọn, không có quảng cáo hoặc bị giới hạn tuổi. Đổi giờ máy lúc ngủ, đổi múi giờ và cập nhật danh mục thân. Đo lại sau mỗi thay đổi ảnh hưởng vật lý.

**Điều kiện dừng.** Nếu bé chỉ khác màu, tăng khác biệt hình khối và phản xạ trước khi thêm kỳ. Nếu người chơi thấy cảm xúc làm hỏng lệnh, bỏ phần giảm hỗ trợ và thử lại với diễn xuất ở sảnh. Nếu S1 lặp để lấy thưởng lấn át mọi môn, ưu tiên biến thể ngắn và mục tiêu đồ chơi tự chọn trước khi tính tới giảm thưởng. Nếu người chơi nhanh chóng thoát sau lột xác, thử lại đoạn bé chủ động cầm món đồ lên. Không tăng thêm thông báo để che vấn đề.

## Nhịp luyện tập và nghỉ

**17/12/2026 · Đã áp dụng trong Pet Life.** [Ảnh và kết quả kiểm tra](../../Docs/Verification/COghePetLife/TrainingRhythm/README.md) · [CSV 15 lịch chơi](../../Docs/Verification/COghePetLife/TrainingRhythm/economy.csv) · [CSV từng lượt](../../Docs/Verification/COghePetLife/TrainingRhythm/session.csv).

Chạy `sh Tools/Tests/PetTrainingEconomy.sh` để so sánh số ngày tới E9. Thêm `--session` để theo dõi từng lượt. Cả hai dùng hành động của mô hình C# như hồ sơ thật. Lịch cũ trước khi đổi luật nằm trong [bản lưu mô phỏng trước triển khai](../../Docs/Verification/COghePetLife/GrowingTogether/economy.csv).

| Mục tiêu thắng/ngày | Ngủ sau phiên cuối | Ngủ sau mỗi phiên | Bỏ qua giấc ngủ |
|---:|---:|---:|---:|
| 2 | 130 | 130 | 139 |
| 4 | 65 | 65 | 98 |
| 6 | 45 | 44 | 97 |
| 8 | 35 | 34 | 97 |
| 12 | 35 | 34 | 95 |

Ngày đầu tính cả ba lượt để lên E2. Hai phiên cách nhau 12 giờ. Nếu ngủ sau phiên, bé hồi đầy sau một giờ rồi tiếp tục tiêu hao tự nhiên 11 giờ. Luân phiên bốn môn, mọi trận đều thắng, lấy điểm phụ mặc định, chăm miễn phí và biến đổi ngay khi đủ điều kiện. Mục tiêu số lượt không được đảm bảo nếu bé không đủ sức. Mô phỏng chỉ dịch đồng hồ giữa các phiên. Đây là dự báo theo lịch định sẵn, chưa đo hành vi người chơi.

Bốn lượt thắng/ngày và ngủ sau phiên cuối cho E3 ngày 3, E6 ngày 20 và E9 ngày 65. 260 lượt thắng, 4.490 XP chăm sóc, 514 XP luyện tập. Với cùng mục tiêu và hoàn toàn không ngủ, bé thiếu lượt trong 83 ngày trước khi đạt E9. Chăm sóc vẫn là nguồn XP chính. Ngủ giúp duy trì nhịp tập. Người chơi thỉnh thoảng ghé nhà vẫn có thể tiến bộ khi nắng hồi.

Sau E2 trong luồng hướng dẫn còn 74 năng lượng và 20 điểm nắng. Có thể tập thêm 6 lượt, phơi nắng rồi thêm một lượt. Khi bắt đầu với đủ 100 năng lượng và 40 điểm nắng, có thể tập 8 + 2 + 1 lượt nếu sức khoẻ và thức ăn cho phép. Mỗi lượt tính phí một lần. Lượt thứ 5 trong cả hai trường hợp vẫn có điểm môn và tài nguyên. Thời gian mỗi bài và số lần thử lại khác nhau nên không suy ra số phút từ số lượt.
