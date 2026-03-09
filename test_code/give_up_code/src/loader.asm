%include "boot.inc"

section loader vstart=0x900

jmp loader_start

gdt_start:              ; GDT表项0必须为空描述符
    dd 0xffffffff
    dd 0x00000000

gdt_code:               ; 代码段描述符
    dw 0xffff           ; 段界限
    dw 0x0000           ; 基地址
    db 0x00             ; 基地址
    db 10011010b
    db 11001111b       
    db 0x00

gdt_data:
    dw 0xFFFF       ; 段限制 0-15位
    dw 0x0000       ; 基地址 0-15位
    db 0x00         ; 基地址 16-23位
    db 10010010b    ; 访问字节: P=1, DPL=00, S=1, E=0, DC=0, RW=1, A=0
    db 11001111b    ; 标志+限制高4位: G=1, D=1, L=0, AVL=0, 限制=1111
    db 0x00 

gdt_stack:
    dw 0xffff       ; 段界限低16位
    dw 0x0000       ; 基地址低16位
    db 0x00         ; 基地址中8位
    db 10010110b       
    ; 第7位为P为(存在位) P为1则存在于内存可以访问 为0访问则触发异常
    ; 六七位为DPL目标特权级 范围为0到3
    ; 第5位为s位为0则代表系统段(Type位中的属性与s位有关) s位为1则代表是内存段(代码段或数据段)
    ; 最后四位为Type位 
    ; 代码段:X(执行) R(读) C(一致性) A(访问位由CPU设置默认为0)
    ; 数据段:X(执行)W(写)E(扩展方向(向上扩展0 向下扩展1))A(访问位由CPU设置默认为0)
    db 11001111b
    db 0x0000       ; 段基址高位
    ; 第1位为G位(粒度位) 为0段界限的单位为字节 为1段界限的单位为4KB
    ; 第6位为DB位(默认操作数大小为) 与栈相关0使用16位栈操作 1使用32位栈操作
    ; 第5位为保留位必须为0
    ; 第4位位AVL位(可用位)由操作系统提供解释 CPU不做处理
    ; 最后四位为段界限高四位

gdt_end:

gdt_descriptor:     ; gdt描述 48位 前16位为界限 后32位为gdt的起始地址
    dw (gdt_end - gdt_start) -1     ; GDT的大小
    dd gdt_start                    ; GDT的起始地址

memstructure_size:
    dw 0
memory_desc:
    times (20*6) db 0x00            ; 每个结构20个字节

CODESEG_SELECTOR equ 0000000000001000b ; 代码段选择子 RPL=0 TI=0 Index=1
DATASEG_SELECTOR equ 0000000000010000b ; 数据段选择子 RPL=0 TI=0 Index=2
STACKSEG_SELECTOR equ 0000000000011000b; 数据段选择子 RPL=0 TI=0 Index=3



loader_start:
    call get_memory_size

    in al, 0x92       ; 读取0x92端口号
    or al, 0x02       ; 将第一位 置1开启
    out 0x92, al      ; 将其结果写回0x92端口
    
    lgdt [gdt_descriptor]
    
    mov eax, cr0
    or eax, 0x00000001; 将PE位置1
    mov cr0, eax
    jmp CODESEG_SELECTOR:pmode_start        ;刷新cs中的选择子 让其正常通过GDT中的基地址

get_memory_size:        ; 通过int 0x15号中断获取内存大小
    xor ebx, ebx        ; 初次使用需要将ebx初始化为0
    mov edx, "SMAP"     ; 校验签名
    mov di, memory_desc ; es:di为存储内存结构描述的地址
e820_get_mem_size:
    mov eax, 0x0000e820 ; 调用e820功能号获取内存容量
    mov cx, 20          ; 内存结构描述大小为20字节
    int 0x15
    jc get_memsize_err  ; 出错
    add di, cx          ; 指向下一个结构
    inc word [memstructure_size]
    cmp ebx, 0          ; ebx为0则代表为最后一个结构
    jnz e820_get_mem_size
    jmp mem_size_check_ok

get_memsize_err:
    mov eax, 0x0000e801 ; 尝试e801中断
    int 0x15
mem_size_check_ok:
    ret
bits 32
pmode_start:
    mov ax, DATASEG_SELECTOR    ; 刷新其他段寄存器的值使其解释为段选择子
    mov ds, ax
    mov ss, ax
    mov es, ax
    mov fs, ax
    mov gs, ax

    mov [ebx], eax
    mov ecx, [ebx]
    jmp $

setup_page:
    mov ecx, 0x1000     ; 4096
    mov esi, 0x00
.clear_pdt:
    mov byte [PDE_BASE_ADDR], 0x00  ; 逐字节清空0x100000把4k空间清理出来
    inc esi
    loop .clear_pdt
.create_pdt:
    mov eax, PDE_BASE_ADDR
    add eax, 0x1000         ; 第一个页表的位置为0x101000
    mov ebx, eax

    or eax, PG_US_U | PG_RW_W | PG_P
    mov [PDE_BASE_ADDR + 0x00], eax     ; 第一个目录项
    mov [PDE_BASE_ADDR + 0xc00], eax    ; 

    sub eax, 0x1000
    mov [PDE_BASE_ADDR + 4092], eax     ; 最后一个页目录项

    mov ecx, 256                        ; 
    mov esi, 0x0000                     ; 
    mov edx, PG_US_U | PG_RW_W | PG_P   ; 属性
.create_pte:
    mov [ebx + esi * 4], edx            ; edx 页表的地址
    add edx, 0x1000                     ; 下一个页表(1个页表4k)的地址
    inc esi
    loop .create_pte

    mov eax, PDE_BASE_ADDR
    add eax, 0x2000                     ; 第二个页表项
    or eax, PG_US_U | PG_RW_W | PG_P
    mov ebx, PDE_BASE_ADDR
    mov ecx, 254
    mov esi, 769
.create_kernel_pde:
    mov [ebx+esi*4], eax
    inc esi
    add eax, 0x1000
    loop .create_kernel_pde
    ret


; bits 16         ; 指定编译器要编译的指令位数
; mov ax, 0x1234
; mov eax, 0x1234 ; 在16位模式下临时使用32位资源 会在指令前添加反转指令0x66

; bits 32         ; 指定编译器要编译的指令位数
; mov ax, 0x1234  ; 在32位模式下临时使用16位资源 会在指令前添加反转前缀0x66
; mov eax, 0x1234 



; mov ax, 0xb800
; mov es, ax
; mov byte es:[0x00], 'L'
; mov byte es:[0x01], 0x0f
; mov byte es:[0x02], 'o'
; mov byte es:[0x03], 0x0f
; mov byte es:[0x04], 'a'
; mov byte es:[0x05], 0x0f
; mov byte es:[0x06], 'd'
; mov byte es:[0x07], 0x0f
; mov byte es:[0x08], 'e'
; mov byte es:[0x09], 0x0f
; mov byte es:[0x0a], 'r'
; mov byte es:[0x0b], 0x0f