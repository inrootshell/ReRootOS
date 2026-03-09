%ifndef BOOT_INC

%define BOOT_INC

MBR_LOAD_ADDR equ 0x7c00        ; MBR加载地址

LOADER_START_ADDR equ 0x900     ; 加载器开始地址

PDE_BASE_ADDR equ 0x100000      ; 页目录表的地址 4k对其内存1M之后的第一个字节

PTE_BASE_ADDR equ 0x101000      ; 紧挨着4k的页目录项

PG_P equ 1b     ; 页表项存在位

PG_RW_R equ 00b ; 只读 读写位 0为只读 1为可读可写

PG_RW_W equ 10b ; 可读可写

PG_US_S equ 000b; 超级用户位

PG_US_U equ 100b; 用户位

%macro init_reg 0               ; 初始化寄存器和栈
    mov ax, cs
    mov ds, ax
    mov es, ax
    mov ss, ax
    mov fs, ax
    mov gs, ax
    mov sp, MBR_LOAD_ADDR
%endmacro

%endif