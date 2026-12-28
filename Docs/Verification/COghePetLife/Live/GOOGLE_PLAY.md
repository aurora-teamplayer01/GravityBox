# Alien Pet · Pet Life 2.0.0 (13) trên Google Play

**Ngày 28/12/2026, giờ Việt Nam.** Đã gửi bản Production lúc 10:35. Lúc 10:42, [Publishing overview](https://play.google.com/console/u/0/developers/5637064096940148363/app/4974079895895643247/publishing) cho biết cả sáu thay đổi đã vào xét duyệt sau khi kiểm tra tự động. Google chưa thông báo phê duyệt tại thời điểm ghi nhận. Managed publishing đang tắt. Khi Google duyệt, bản cập nhật sẽ được phát hành 100% tại 178 thị trường đã chọn.

- **Ứng dụng** [Alien Pet: Escape Puzzle](https://play.google.com/store/apps/details?id=com.gravityboxlab.venom) · `com.gravityboxlab.venom` · cập nhật từ 1.0.9 (12). Play Console báo không có mẫu thiết bị nào vừa mất hỗ trợ.
- **Sáu thay đổi** gồm bản Production, [mô tả ngắn](../../../Marketing/AlienPet/GooglePlay/2026-12-28/short-description.txt), [mô tả đầy đủ](../../../Marketing/AlienPet/GooglePlay/2026-12-28/full-description.txt) và ba nhóm ảnh en-US. Điện thoại, tablet 7 và 10 inch dùng chung [tám ảnh gốc](../../../Marketing/AlienPet/GooglePlay/2026-12-28/review.html).
- **Lưu game** Pet Life giữ tệp cũ trên máy, tạo hồ sơ chơi riêng và hỏi lại quyền. Tiến độ, Drops và phần thưởng từ Escape Puzzle không chuyển sang Pet Life. Mô tả và [ghi chú phát hành](../../../Marketing/AlienPet/GooglePlay/2026-12-28/release-notes.txt) đã ghi rõ thay đổi.
- **Quyền riêng tư** [Chính sách công khai](https://cj.suri.house/alien-pet-privacy#pet-life) mô tả bản mới và giữ phần dành cho phiên bản cũ. Đã kiểm tra trang trả về HTTP 200 sau khi [triển khai site-v1.0.8](https://github.com/aurora-teamplayer01/g005-color-drop/actions/runs/52214368151). Giữ khai báo nhóm tuổi 9–12 và 13–15, có quảng cáo, và thông tin an toàn dữ liệu đang áp dụng cho các phiên bản được phân phối.

## Gói đã nộp

Hai tệp nằm trong `Builds/AlienPet/GooglePlay/` tại máy build. Dùng SHA-256 để phân biệt với tệp cũ cùng tên được tạo ngày 25/12.

| Tệp | Số byte | SHA-256 |
|---|---:|---|
| `AlienPet-2.0.0-13.aab` | 56.895.251 | `314071378a6620e0a29d60976ae9135ca77cddfcc78eae807d46bc6aafe570ad` |
| `AlienPet-2.0.0-13-symbols.zip` | 20.567.092 | `19d4d29d6ffd673e2dd211a89480a5a5cc15bd14c9ebc6c5af550ff0ac7d1bae` |

Chữ ký tải lên khớp bản 12. Bundletool kiểm tra thành công. ARM64 IL2CPP, min SDK 26, target SDK 36, Home và 50 phòng. Đã kiểm tra căn chỉnh 16 KB và so Build ID của `libunity`, `libil2cpp`, `libmain` với tệp ký hiệu. Play Console đã nhận ZIP ký hiệu native cho mã 13. Các quyền, yêu cầu tính năng và hỗ trợ màn hình trên manifest không đổi so với mã 12.

## Kiểm chứng ngày 28/12

| Bài thử | Kết quả |
|---|---|
| Cài mới trên điện thoại giả lập Android 16, chọn dưới 13 | Qua ba phòng đầu với 3 sao mỗi phòng. [Kết quả C03](img/2026-12-28/petC03out.png) đạt tổng 24 XP. Ăn, tắm và chơi bóng nâng lên 30 XP. Đóng hẳn game giữa khi ấp, [mở lại](img/2026-12-28/childReturnEgg.png), [nở E1](img/2026-12-28/childE1done.png) và vào [C04](img/2026-12-28/childC04.png). |
| Nâng cấp 12 → 13 trên tablet giả lập Android 16 | Giữ mã ứng dụng của hệ điều hành và thời điểm cài đầu. [Màn lựa chọn 18+](img/2026-12-28/tabPrivacy.png) xuất hiện trước khi gọi dịch vụ. Từ chối cả hai, thắng C01, tắt và mở lại [C02](img/2026-12-28/tabReopen.png). |
| Bảy trường hợp Android QA | Đạt cả bảy. Trẻ em, thiếu niên, chưa rõ tuổi và từ chối đều tắt hai dịch vụ. Đã kiểm tra riêng Analytics, riêng quảng cáo và thu hồi quyền. Firebase nhận luồng bắt đầu, thua, thử lại và thắng. AdMob thử tải banner, quảng cáo xen kẽ và video thưởng. |
| [OPPO và hồ sơ nâng cấp](../Oppo20261228/README.md) | Đã bỏ điều kiện phút tương tác. E2 cần 125 XP và các điều kiện chăm sóc, ngày nuôi, luyện tập cùng tài nguyên. Đồng hồ ấp trứng vẫn riêng. Hồ sơ cũ 119 XP thành 133 XP một lần. Đã ghi nhận E2 và mở C07. |
| Kiểm thử tự động | Qua các bộ PetPlay, PetGrowth, PetGlassIntro, PetLife, PetDays, PetGestures, PetCareHistory, PetInk, PetAdPolicy, PetRewards, PetIncubation và PetCampaign. Đã chạy thêm mô phỏng kinh tế luyện tập và kiểm tra thao tác trên macOS. |

Hai ca Android 16 chạy ngoại tuyến bằng APK do bundletool dựng từ gói gửi duyệt và ký cục bộ. Chưa kiểm chứng phân phối bản 13 qua CH Play trên thiết bị thật. Ảnh thử trong báo cáo nằm ngoài bộ tám ảnh cửa hàng.

## Đo lường và cảnh báo

Đã đối chiếu ba đơn vị AdMob của Alien Pet trong gói Production với dashboard ở trạng thái Ready. Mã banner kết thúc bằng `2373866483`, xen kẽ `7274839373`, thưởng `1245541087`. Không có ID thử, Tenjin, Unity Ads hay Billing. Dưới 18 tuổi và chưa rõ tuổi tắt cả quảng cáo lẫn Analytics. Từ 18 tuổi, hai lựa chọn ban đầu hiện On. Game chỉ dùng quyền sau khi người chơi xác nhận và kiểm tra thêm điều kiện UMP cho quảng cáo.

Play Console có hai cảnh báo không chặn gửi duyệt.

1. Khai báo Advertising ID của ứng dụng vẫn là Yes. Tương tự bản 12, gói 13 không xin quyền `AD_ID`. Trên Android 13 trở lên điều này hạn chế đo quảng cáo. Thiết bị Android cũ hơn có thể xử lý ID theo SDK và cài đặt thiết bị. [Tài liệu Google](https://support.google.com/googleplay/android-developer/answer/6048248?hl=en).
2. Không có tệp mapping Java/Kotlin. Gradle đặt `minifyEnabled false`, nên không sinh mapping R8. Tệp ký hiệu native đã tải riêng.

Lượt kiểm thử quảng cáo dùng đơn vị thử. Doanh thu và tỷ lệ lấp đầy thực tế chỉ đánh giá được sau phát hành. Đối chiếu `ad_revenue` cho người bật cả hai quyền, tránh tính hai lần với `ad_impression`. Xem [quy trình kỹ thuật](README.md) và [ảnh kiểm thử quảng cáo](review.html).
