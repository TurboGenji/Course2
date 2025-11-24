.586p
.model flat, stdcall
includelib kernel32.lib


.code
getmin proc uses ebp arr: dword, len: dword

mov ecx, len
mov ebx, arr
mov eax, [ebx]
cycle:
mov ebp, [ebx + ecx * 4 - 4]
cmp ebp, eax
jg skip
mov eax, ebp
skip:
loop cycle

ret
getmin endp

getmax proc uses ebp arr: dword, len: dword

mov ecx, len
mov ebx, arr
mov eax, [ebx]
cycle:
mov ebp, [ebx + ecx * 4 - 4]
cmp ebp, eax
jl skip
mov eax, ebp
skip:
loop cycle

ret
getmax endp
end