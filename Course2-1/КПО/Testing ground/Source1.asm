.586P
.model flat, stdcall
includelib kernel32.lib

.code

sum proc
	mov eax, [esp + 4]
	add eax, [esp + 8]
	ret
sum endp

end