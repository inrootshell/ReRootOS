%include "boot.inc"

section code vstart=MBR_LOAD_ADDR

init_reg                ; 初始化寄存器

call read_loader        ; 读取磁盘中的加载器

jmp LOADER_START_ADDR   ; 跳转到loader

resb 10                 ; 保留10个字节的空位

read_loader:
    push ax
    push bx
    push cx
    push dx
    mov dx, 0x1f2           ; 设置要读取扇区的个数
    mov al, 0x01
    out dx, al
    mov dx, 0x1f3           ; 设置LBA28位地址 低 要读取第二扇区的512字节
    mov al, 0x02
    out dx, al
    mov dx, 0x1f4           ; 中位
    mov al, 0x00
    out dx, al
    mov dx, 0x1f5           ; 高位
    mov al, 0x00
    out dx, al
    mov dx, 0x1f6           ; 设置LBA最高4位以及设置读取主盘开启LBA寻址
    mov al, 0xe0            ; 低四位为LBA最高四位 第四位为主盘或从盘(0, 1) 第6位为寻址模式(LBA 1, CHS 0)
    out dx, al
    mov dx, 0x1f7           ; 向控制寄存器发送读命令
is_not_ready:           
    in al, dx               ; 读取当前状态
    test al, 0x80           ; 检测第8位是否繁忙
    jnz is_not_ready        ; 如果与的结果不为0则代表忙位为1
    test al, 0x40           ; 检测就绪位是否为1(第6位)
    jz is_not_ready         ; 如果为0则代表就绪位为0
    mov al, 0x20            ; 不忙且就绪则发送读命令
    out dx, al
is_busy:
    in al, dx               ; 读取当前状态
    test al, 0x80           ; 检查忙位
    jnz is_busy
    test al, 0x08           ; 检查数据就绪位(数据是否就绪)
    jz is_busy              ; 为1则就绪
    test al, 0x01           ; 检查错误位是否为1
    jnz read_err            ; 为1则跳转到错误处理子例程
    mov dx, 0x1f0           ; 数据就绪且没错误 开始读数据
    mov cx, 256             ; 读256个字
    mov bx, LOADER_START_ADDR   ; 设置加载器的地址
read:                       ; 将第二扇区的数据读入0x900
    in ax, dx
    mov es:[bx], ax
    add bx, 2
    loop read
    jmp end                 ; 执行到这里说明没有错误跳转到函数结束
read_err:
    call read_disk_err
end:
    pop dx
    pop cx
    pop bx
    pop ax
    ret

read_disk_err:                  ; 磁盘读取错误
    mov ax, 0xffff
    mov bx, 0xffff
    mov cx, 0xffff
    mov dx, 0xffff

    ret

times 510-($-$$) db 0x00
end_flag db 0x55, 0xaa

times 512 db 0x00

times 512 db 0xff