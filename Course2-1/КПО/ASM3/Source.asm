.586P
.MODEL FLAT, stdcall
includelib kernel32.lib

ExitProcess PROTO: DWORD
.stack 4096

.const

.data
myBytes byte 10h, 20h, 30h, 40h
myWords word 8h, 3Bh, 44h, 5Fh, 99h
myDoubles dword 1, 2, 3, 4, 5, 6
myPointer dword myDoubles
arr dword 1,2,3,4,5,6,0

.code

check proc uses ebp
mov ebp, 0
mov ecx, [esp + 12]
mov ebx, 1
mov edx, [esp + 8]
cycle:
add ebp, [edx + ecx * type edx - type edx]
mov edi, [edx + ecx * type edx - type edx]
cmp edi, 0
jne skip
mov ebx, 0
skip:
loop cycle
mov eax, ebp
ret
check endp

main proc
mov esi, offset myWords
mov ax, [esi + 4]
mov bx, [esi + 2]
push lengthof arr
push offset arr
call check
push -1
call ExitProcess
main endp
end main