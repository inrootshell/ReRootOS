%include "bootloader.inc"

section loader_code vstart=LOADER_START_MEM_ADDR

; loader入口 
start:
    
; 进入保护模式
entry_pmode:

; ; 获取磁盘信息
; get_disk_info:
;     mov ah, 0x08        ; 获取磁盘参数功能号
;     mov dl, 0x80        ; 驱动器号(第一块硬盘)
;     int 0x13

; ; 获取磁头数
;     inc dh              ; 最大磁头数 从0开始需要+1
;     mov [max_head], dh

; ; 获取扇区数
;     mov byte [max_sector], 0x3f  ; 获取低6位数据的掩码
;     and [max_sector], cl

; ; 获取柱面数
;     xor ax, ax
;     mov al, cl          ; 取出高两位
;     shl ax, 2
;     mov al, ch          ; 拼凑出10位的柱面数
;     mov [max_cylinder], ax

;     ret

; ; 获取内存信息
; get_memory_info:

; ; 内存信息
; mem_info:               ; 内存信息
;     times (10*20) db 0x00

; ; 磁盘信息
; disk_info:
;     max_head     db 0x00    ; 最大磁头数(8bit)
;     max_sector   db 0x00    ; 最大扇区数(6bit)
;     max_cylinder dw 0x0000  ; 最大柱面数(10bit)

; GDT表项
gdt_entry:
    null_gdt dq 0x0000000000000000
    code_gdt dq 0x0000000000000000
    data_gdt dq 0x0000000000000000
gdt_end:

; IDT表项
idt_entry:
    dq 0x0000000000000000
    dq 0x0000000000000000
idt_end:

gdt_ptr:
    dd 0x00000000
    dw 0x0000
idt_ptr:
    dd 0x00000000
    dw 0x00000