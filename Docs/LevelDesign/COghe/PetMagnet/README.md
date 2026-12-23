# Magnet Lab · Campaign 31–40

> Tư liệu phiên bản 22/12. Từ 23/12/2026, [Flux Lab](../PetFlux/README.md) thay thế chương này trong Pet Life.

**Cực xanh hút, cực đỏ cam đẩy.** Thao tác vẫn là kéo, ngắm rồi thả. Khác biệt nằm ở cách người chơi đọc quỹ đạo. Thử cùng một góc bật khi cực nằm trên rồi nằm dưới đường bay. Cực xanh phía trên kéo COghe lên, nhưng một cực xanh ở dưới có thể khiến nó đáp hụt.

[Chương Foundry](../PetFoundry/README.md) · [Quy tắc thiết kế](../../../COGHE_LEVEL_DESIGN_RULES.md) · [Mỹ thuật](../../../ArtDirection/COghe/STYLE_RULES.md) · [Xem ảnh và đường bay](../../../Verification/PetMagnet/review.html) · [Kiểm chứng](../../../Verification/PetMagnet/README.md)

## Thứ tự mở phòng

Từ Home chọn **Campaign**. Dùng nút phía trên bên phải đến **31–40**. Khi hoàn tất C30, bản đồ ưu tiên phòng đầu tiên chưa qua. Trong bản chơi thường, qua C35 cần E6 và tổng 390 điểm tập để sang C36. Bản thử mở sẵn có thể chọn trực tiếp. Không đổi tiến trình của bản phát hành Alien Pet.

Tên phòng dẫn đến hồ sơ. Bấm số chốt để mở sơ đồ. Cột lực ghi số chặng có từ trường và số chặng có hai cực trong đó. XP ghi lần thắng đầu và lần chơi lại.

| Phòng | Thử thách | Chốt | Có lực / cặp | Lỗ | Cấp · tổng tập | XP |
|---|---|---:|---:|---|---|---:|
| [C31 · Pole Position](C31/README.md) | Đọc lực hút bằng đường ngắm | [39](C31/route.svg) | 10 / 0 | tường phải | E5 · 230 | 1461 / 487 |
| [C32 · Push Off](C32/README.md) | Dùng cực đẩy ở cả hai phía đường bay | [40](C32/route.svg) | 12 / 0 | trần | E5 · 230 | 1683 / 561 |
| [C33 · Crosswind](C33/README.md) | Đổi cách ngắm sau khi quay đầu | [41](C33/route.svg) | 14 / 0 | tường trái | E5 · 230 | 1938 / 646 |
| [C34 · Coil Tower](C34/README.md) | Canh điểm xuất phát sau khi bệ nâng | [42](C34/route.svg) | 15 / 0 | trần | E5 · 230 | 2229 / 743 |
| [C35 · Split Field](C35/README.md) | Chọn dấu trên đường đi xuống | [43](C35/route.svg) | 14 / 5 | đáy | E5 · 230 | 2565 / 855 |
| [C36 · Tidal Pull](C36/README.md) | Cảm nhận lực hút qua mặt nước | [44](C36/route.svg) | 16 / 2 | tường phải | E6 · 390 | 2952 / 984 |
| [C37 · Reverse Flow](C37/README.md) | Chia quãng lặn khi dòng mạnh hơn | [45](C37/route.svg) | 18 / 3 | tường trái | E6 · 390 | 3396 / 1132 |
| [C38 · Hot Circuit](C38/README.md) | Lấy đà từ hơi nóng giữa các cực | [46](C38/route.svg) | 19 / 3 | tường phải | E6 · 390 | 3906 / 1302 |
| [C39 · Twin Cores](C39/README.md) | Quyết định sau khi ra khỏi bể | [47](C39/route.svg) | 19 / 5 | trần | E6 · 390 | 4494 / 1498 |
| [C40 · Magnetic Storm](C40/README.md) | Đọc đồng thời mặt nước, nhịp nhiệt và hai cực | [48](C40/route.svg) | 22 / 5 | trần | E6 · 390 | 5169 / 1723 |

## Đọc sơ đồ

- Nhìn chính diện từ bệ **00**. Số 01 là chốt M01. Mũi tên thẳng mô tả thứ tự đáp, không phải góc ngắm. Mũi tên cùng màu quanh tâm cho biết hướng lực. Tất cả cực được vẽ để đối chiếu. Trong game chỉ cực tương ứng đích kế tiếp hoạt động.
- Đường tím nét đứt qua các bệ mang hậu tố **b** là cách đi khác. Chọn từ đầu nhánh rồi theo cùng nhánh đến khi nhập lại. Có thể quay về bệ trước chỗ phân nhánh để đổi đường. Đoạn đứt màu vàng mô tả hành trình của bệ động.
- Mặt nước ban đầu là nét xanh liền, mực cao nhất là nét đứt. Các mũi tên xanh cạnh nhau chỉ hướng dòng ngược. Vùng cá nằm trên đoạn **tới** bệ FI. Bệ nhãn A cho phép lấy hơi. Tọa độ 00 là mặt đỡ, tâm COghe xuất phát cao hơn 47 mm. Ở C40 người chơi tự đọc dấu hiệu trong phòng. Các bước giải chỉ nằm trong hồ sơ kỹ thuật.

## Trợ lực và phần thưởng

| Phòng | Lực bật | Khiên và nạp lại | Cờ | Ba sao | Số bệ laser |
|---|---|---|---|---|---:|
| C31 | M04, M18 | M02, M23 | M29 | M07, M22, M36 | 6 |
| C32 | M04, M19 | M02, M24 | M30 | M08, M17, M37 | 7 |
| C33 | M04, M19 | M02, M25 | M31 | M06, M17, M38 | 7 |
| C34 | M04, M19 | M02, M25 | M32 | M05, M18, M39 | 8 |
| C35 | M04, M19 | M02, M26 | M33 | M11, M22, M40 | 8 |
| C36 | M04, M20 | M02, M26 | M33 | M07, M19, M41 | 8 |
| C37 | M04, M20 | M02, M26 | M34 | M10, M22, M42 | 8 |
| C38 | M04, M21 | M02, M28 | M36 | M09, M19, M43 | 9 |
| C39 | M04, M20 | M02, M27 | M34 | M09, M25, M44 | 9 |
| C40 | M04, M22 | M02, M31 | M36 | M09, M24, M45 | 10 |

Lực bật nâng trần lên 150%. Khiên thường có tối đa ba lần đỡ. Nạp lại bù phần đã mất. Cờ hoạt động khi đã đáp đúng bệ, giữ nút phải 2 giây để trở lại. Bệ laser bắt đầu đếm 3 giây khi chạm thật. Cờ, sao, trợ lực và laser dùng các bệ riêng. Đủ ba sao nhận thêm 3 Drops. Các phòng phải qua được khi không dùng trợ lực.

Trợ lực gốc có hiệu lực khi nhặt. Trong Ad Lab, đứng yên 3 giây tại bệ đủ điều kiện có thể mở đề nghị nâng cấp tùy chọn. Không yêu cầu quảng cáo để nhận trợ lực gốc hoặc qua cửa. [Vị trí](../../../../Studies/PetLife/Assets/LifeBoostMap.cs) · [Nâng cấp](../../../../Studies/PetLife/Assets/LifeBoostOffer.cs) · [Điểm gọi về](../../../../Studies/PetLife/Assets/LifeRecall.cs).

## Bốn bể nước

| Phòng | Bể | Mực nước (mm) | Kích hoạt | Thời gian dâng (s) | Rời bệ · dòng ngược (m/s²) | Túi khí |
|---|---|---:|---|---:|---|---|
| C36 | M05–M12 | 456 → 646 | M05 | 19 | M07 · 1.78 | M05, M08, M11 |
| C37 | M05–M16 | 478 → 687 | M05 | 14 | M09 · 2.18 | M05, M08, M11, M14 |
| C39 | M05–M14 | 512 → 725 | M05 | 13 | M10 · 2.24 | M05, M08, M11, M13 |
| C40 | M05–M14 | 520 → 765 | M05 | 11 | M09 · 2.32 | M05, M08, M11, M13 |

Nước tác động theo mức ngập và vận tốc của từng hạt. Bình khí giảm một nửa tốc độ mất hơi. Khi ngập hoàn toàn, gia tốc nổi là 6,30 m/s² và gia tốc cản là `−v × (2,1 + 0,31 × |v|)` trước khi cộng dòng ngược. Bản thường đặt bình gần lối vào, Ad Lab đặt trên M01. Khí, cá và lực dùng cùng mặt nước. Luồng hơi không đẩy hạt đã chìm. [Bố trí bể](../../../../Studies/PetLife/Assets/Editor/TankLayout.cs) · [Mực nước](../../../../Studies/PetLife/Assets/BoostWater.cs) · [Chuyển động](../../../../Studies/PetLife/Assets/TankChamber.cs).

## Vật lý và kiểm chứng

1. Mỗi lần đáp cần ít nhất hai điểm tựa hợp lệ trên đúng chốt. Bệ động chạy trong 0,68 s. Cửa chỉ mở khi đủ chốt và bệ dừng. Một vòng chỉ tính một lần thắng, kể cả khi tiếp tục từ save.
2. [Cực từ](../../../../Studies/PetLife/Assets/MagneticField.cs) không có khối va chạm. Với `q = (tâm cực − vị trí hạt) / bán kính`, gia tốc trong vòng là `3,493856 × S × q × (1 − |q|²)²`. Ngoài vòng lực bằng 0. Hai cực cộng vectơ và giới hạn tổng 8,4 m/s². [Đường ngắm và chuyển động](../../../../Studies/PetLife/Assets/TankChamber.cs) dùng chung hàm lực. [SlimePilot](../../../../Studies/PetLife/Assets/World/SlimePilot.cs) chỉ mô phỏng thao tác kiểm thử trên máy tính.
3. Thử lực thường, không booster, rồi thử từng trợ lực và nhánh phụ. Đo thời gian, số lần hụt, chạm nhầm, tỉ lệ bỏ, chi phí khung hình và GC riêng. Nhiều chốt hơn không tự chứng minh độ khó cao hơn.
4. PM1 · 22/12/2026. Sơ đồ và bảng dùng cùng dữ liệu với [MagnetLayout](../../../../Studies/PetLife/Assets/Editor/MagnetLayout.cs). Khi đổi hình học cần cập nhật sơ đồ, đường giải và mã hồ sơ. Xem [nhật ký kiểm chứng](../../../Verification/PetMagnet/README.md) để biết lệnh, môi trường và kết quả đã chạy. Mọi phần thiếu bằng chứng vẫn **chưa kiểm chứng**.
