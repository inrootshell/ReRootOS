%include "bootloader.inc"

section mbr_code vstart=MBR_LOAD_MEM_ADDR

bits 16
; 程序的开始 
start:                              ; 初始化寄存器和栈顶
    xor ax, ax
    mov ds, ax
    mov es, ax
    mov ss, ax
    mov sp, MBR_LOAD_MEM_ADDR

; 读取loader
    mov bx, LOADER_START_MEM_ADDR
    mov ax, 0x0200 | LOADER_LENGTH
    mov cx, 0x0000 | LOADER_START_CHS_ADDR
    mov dx, 0x0080
    int 0x13

    jnc read_loader_ok              ; 中断成功后跳转

; 重置磁盘驱动器
    mov ah, 0x00
    mov dl, 0x00
    int 0x13
    jmp start

; 读取loader成功后
read_loader_ok:
    call get_disk_info              ; 获取磁盘信息
    call get_mem                    ; 获取内存信息

    jmp 0x0000:LOADER_START_MEM_ADDR; 跳转到loader执行

; 获取磁盘参数信息
get_disk_info:
    ; mov dl, 0x08                    ; 磁盘驱动器号
    ; mov ah, 0x41                    ; 查看是否支持扩展
    ; mov bx, 0x55aa                  ; 
    ; int 0x13
    ; jc .use_chs                     ; 中断调用失败使用chs

    ; cmp bx, 0x55aa                  ; 不支持扩展模式则跳转到
    ; jne .use_chs

; 使用chs
.use_chs:
    mov ah, 0x08                    ; 获取磁盘参数功能号
    mov dl, 0x80                    ; 驱动器号(第一块硬盘)
    int 0x13

; 获取磁头数
    inc dh                          ; 最大磁头数 从0开始需要+1
    mov [max_head], dh

; 获取扇区数 
    mov byte [max_sector], 0x3f     ; 扇区数为cl低6位 使用0x3f(0011 1111)掩码获取低6位的扇区数
    and [max_sector], cl

; 获取柱面数
    xor ax, ax
    mov al, cl                      ; 取出高两位
    shl ax, 2
    mov al, ch                      ; 拼凑出10位的柱面数
    mov [max_cylinder], ax          ; 保存柱面号

    ret

; 获取内存容量
get_mem:
    xor ebx, ebx                    ; 初次调用e820需要置为0
    mov edx, INT0x15_E820_FLAG      ; e820的中断签名(SMAP)
    mov di, mem_info                ; 指向保存ards的地址

; 获取所有ARDS
.get_all_ards:
    mov eax, 0xe820                 ; 调用e820号中断 每次都需要重新设置
    mov ecx, ARDS_SIZE              ; ARDS结构的大小(24字节)
    int 0x15
    jc .e820_failed                 ; 失败则跳转到识别处理子程序
    add di, cx                      ; 指向下一个结构

    inc word [mem_ards_count]
    test ebx, ebx                   ; ebx为0则表示为最后一个ARDS结构
    jnz .get_all_ards               ; 不为0则继续获取下一个
    jmp get_mem_ok                  ; 为0则跳转到get_mem_ok

; e820功能号失败后
.e820_failed:                       ; e820失败尝试e801 否则尝试88
    mov ax, 0xe801
    int 0x15                        ; 获取内存容量
    jc .e801_failed
    mov word [mem_ards_count], INT0x15_E801_CODE
    mov [di], ax                    ; 低15MB单位为1KB
    add di, 2
    mov [di], bx                    ; 16MB到4GB内存 64KB为单位
    jmp get_mem_ok

; e801功能号失败后
.e801_failed:
    mov ah, 0x88                    ; 最大识别64MB内存而且只能识别1MB以上的内存
    int 0x15
    jc .halt
    mov word [mem_ards_count], INT0x15_88_CODE
    mov [di], ax                    ; 1MB以上内存单位为1KB
    jmp get_mem_ok

; 所有获取内存信息的功能号失败后
.halt:                              
    hlt                             ; 所有获取内存信息的中断都失败后停机
    jmp .halt

; 任何一个获取内存信息功能号成功后
get_mem_ok:                         ; 获取内存信息成功后返回
    ret

; 磁盘信息
disk_info:
    max_head     db 0x00            ; 最大磁头数(8bit)
    max_sector   db 0x00            ; 最大扇区数(6bit)
    max_cylinder dw 0x0000          ; 最大柱面数(10bit)

; 内存信息
mem_info:
    times (10*ARDS_SIZE) db 0x00    ; 预留10个内存地址结构 每个结构24个字节
mem_ards_count dw 0x0000            ; 计算有几个ARDS结构块

times 510-($-$$) db 0x00
db 0x55, 0xaa