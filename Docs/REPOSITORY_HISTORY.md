# Mốc lưu của GravityBox

`main` chứa các builder Spatial cho bản phát hành, Slime S1–S20 và nguyên mẫu Pet Evolution. Chọn đúng menu build cho bản cần chạy.

| Bản | Điểm vào |
| --- | --- |
| Alien Pet Spatial · Android và iOS | [Google Play](Marketing/AlienPet/GooglePlay/2026-10-29/EXPORTS-README.txt) · [App Store](Marketing/AlienPet/AppStore/2026-11-16/START-HERE.md) |
| Slime S1–S20 | [Thiết kế campaign](Verification/COgheSlimeProduct/README.md) |
| Pet Evolution và Particle Lab | [Kế hoạch](../PLANS/COGHE_PET_EVOLUTION_PLAN.md) · [Bản thử](Verification/ComicParticleLab/README.md) |

Mốc trước lần gộp ngày 14/12/2026 có tên `archive/main-before-consolidation`, `archive/NewGraphic`, `archive/IOS` và `archive/codex/coghe-pet-evolution`. Các thử nghiệm cũ dùng tiền tố `archive/` theo sau là tên nhánh cũ. Ví dụ `archive/claude/slime-compare`, `archive/art/bakery-49` và `archive/marketing/coghe-ios-ua-2026-10`.

Để mở lại bản cũ trên một nhánh tạm, chạy

```sh
git fetch --tags
git switch -c codex/review-slime archive/claude/slime-compare
```

Unity tạo lại `Library` và `Logs` khi mở dự án. Cache profile, gói phân phối và bản build tạo ra để test nằm ngoài Git. [Hướng dẫn khôi phục SDK và mở dự án](../README.md#bắt-đầu-trên-máy-khác).
