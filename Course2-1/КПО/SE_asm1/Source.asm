.586P
.model flat, stdcall
includelib SE_asm1a.lib
.stack 4096
getmin PROTO : dword, : dword
ExitProcess PROTO: dword

.data
arr sdword 3,2,1,4,-5,6,7,8,9,10
res sdword 0
.code


main proc
push 10
push offset arr
call getmin
mov res, eax
push -1
call ExitProcess
main endp
end main