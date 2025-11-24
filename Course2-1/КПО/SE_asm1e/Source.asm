.586p
.model flat, stdcall
includelib libucrt.lib

includelib SE_asm1d.lib
getmin proto : dword, :dword
getmax proto : dword, :dword
print proto :dword
includelib kernel32.lib
ExitProcess PROTO : dword


.stack 4096

.data
ok dword 1,2,3,4

.code


main proc
push lengthof ok
push offset ok
call getmin
push eax
push lengthof ok
push offset ok
call getmax
pop ebx
add eax, ebx
push eax
call print
push -1
call ExitProcess
main endp
end main