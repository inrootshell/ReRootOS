%ifndef MBR_INC

%define MBR_INC

MBR_LOAD_ADDR equ 0x7c00        ; mbr 加载地址

LOADER_ADDR equ 0x8200          ; 加载器地址

RESET_DISK_MAX_COUNT equ 0x05    ; 读盘最大次数

%endif