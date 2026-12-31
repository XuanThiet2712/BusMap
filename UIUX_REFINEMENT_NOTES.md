# BUS MAP - UI/UX refinement notes

## Ban tinh chinh bo sung
- Danh sach khu vuc ban do chi con 2 mo hinh: `demo_nho` (demo hoc thuat, offline) va `hcm_q1_3_5_10` (mang duong/tram thuc te TP.HCM).
- Da loai bo cac thu muc du lieu khong con su dung: `demo_lab`, `demo_9`, `hcm_q1`, `hcm_q3`, `hcm_q5`, `hcm_q10`.
- Them checkbox `Hien huong di` tren thanh lop ban do. Mac dinh bat; tat checkbox se an mui ten, bat lai se hien lai.
- Mot mui ten tren canh mot chieu; hai mui ten nguoc chieu tren canh hai chieu. Lop mui ten chi phuc vu quan sat, khong sua `RoadGraph`, `PathFinder`, `BusPlanner` hoac ket qua tim duong.

## Kiem thu
- Da kiem tra tinh nhat quan khai bao control, event handler va property hien thi.
- Da kiem tra hai bo du lieu con lai co cac tep CSV can thiet.
- Chua the build/run WinForms trong moi truong dong goi nay vi khong co MSBuild/.NET SDK va Windows Forms runtime. Can mo solution bang Visual Studio 2022 tren Windows de build va chay demo thuc te.
