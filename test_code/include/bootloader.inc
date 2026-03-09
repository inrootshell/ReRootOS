%ifndef BOOTLOADER_INC

%define BOOTLOADER_INC

MBR_LOAD_MEM_ADDR equ 0x7c00        ; mbr被加载的地址

LOADER_START_MEM_ADDR equ 0x0900    ; loader要加载到内存的地址

LOADER_START_CHS_ADDR equ 000011b   ; loader 起始chs扇区地址

LOADER_LENGTH equ 0x01              ; loader 的长度(所占扇区数)

ARDS_SIZE equ 0x18                  ; e820返回的ARDS结构的大小24(byte)

INT0x15_E801_CODE equ 0xffff        ; e801功能号标志(e820功能号失败后将该码(-1)写入mem_ards_count中)

INT0x15_88_CODE equ 0xfffe          ; 0x88功能号标志(e801功能号失败后将该码(-2)写入mem_ards_count中)

INT0x15_E820_FLAG equ 0x534D4150    ; 0x15中断e820功能号的签名('SMAP')

%endif