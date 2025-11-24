.586p
.model flat, stdcall
includelib kernel32.lib
ExitProcess proto :dword
includelib libucrt.lib
includelib "C:\BELSTU\Course2-1\LibForCourse\IOLib.lib"
print proto :dword
read proto
init_console proto
includelib "C:\BELSTU\Course2-1\LibForCourse\ExtraLib.lib"
lexequal proto :dword, :dword
random proto
.stack 4096
.const
_CONST5_100 byte "2", 0
_CONST8_200 byte "Hi", 0
_CONST9_200 byte "no", 0
_CONST11_200 byte "Hi", 0
_CONST16_201 byte "Удачи", 0
_CONST25_200 byte "Key", 0
.data
i_100 word 0
i_200 dword 0
s_200 byte 0
c_200 byte 0
k_200 word 0
x_200 word 0
n_200 word 0
h_200 byte 0
f_200 dword 0
.code
func_000 proc 
push 2
pop eax
mov i_100, ax
push offset _CONST5_100
pop eax
push eax
call print
movzx eax, i_100
push eax
pop eax
movzx eax, i_100
ret
xor eax, eax
ret
func_000 endp
main proc
call init_console
push offset _CONST8_200
push offset _CONST9_200
call lexequal
push eax
push 1
pop ebx
pop eax
add eax, ebx
push eax
pop eax
mov s_200, al
push offset _CONST11_200
pop eax
mov i_200, eax
push i_200
pop eax
push eax
call print
push 1
pop eax
mov c_200, al
cycle0:
push offset _CONST16_201
pop eax
push eax
call print
movzx eax, k_200
push eax
push 1
pop ebx
pop eax
add eax, ebx
push eax
pop eax
mov k_200, ax
cmp k_200, 3
jl cycle0
push 11010b
pop eax
mov x_200, ax
push 1AB2h
pop eax
mov n_200, ax
push 'd'
pop eax
mov h_200, al
push offset _CONST25_200
pop eax
mov f_200, eax
push 1
movzx eax, n_200
push eax
movzx eax, x_200
push eax
pop ebx
pop eax
mul ebx
push eax
push 3
pop ebx
pop eax
cmp ebx, 0
je dividebyzero15
div ebx
push eax
xor edx, edx
pop eax
pop ebx
sub eax, ebx
push eax
push 0
pop ebx
pop eax
cmp ebx, 0
je dividebyzero15
div ebx
push edx
xor edx, edx
pop eax
dividebyzero15:
mov x_200, ax
call read
mov i_200, eax
push i_200
pop eax
push eax
call print
push -1
call ExitProcess
main endp
end main