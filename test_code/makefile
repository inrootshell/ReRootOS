COMPILER:=nasm

TARGET:=bin/mbr.bin

DISK_PATH:=D:/Users/ReRoot/Softwares/Bochs/Bochs-2.7/boot.img

SOURCE:=boot/mbr.asm

FORMAT:=bin

INCLUDE_PATH:=include

${TARGET} : ${SOURCE}
	${COMPILER} -f ${FORMAT} -o $@ -I ${INCLUDE_PATH} $^

write : ${TARGET}
	dd if=${TARGET} of=${DISK_PATH} bs=512 count=1 conv=notrunc 

.PHONY : write