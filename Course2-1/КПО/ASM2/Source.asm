.586P
.MODEL FLAT, STDCALL
includelib kernel32.lib

ExitProcess PROTO : DWORD
MessageBoxA PROTO : DWORD,: DWORD, : DWORD, : DWORD

.STACK 4096

.CONST
d dword 2d
b dword 3d

HW DD ?

.DATA
temp dword 0d
MB_OK EQU 0
STR1 byte "Lab2", 0
STR2 byte "Результат суммы =  "

.Code

main PROC
	START: 
		mov eax, d
		add eax, b
		
		add eax, 48d
		mov STR2 + (lengthof STR2 - 1), al

		push MB_OK
		push OFFSET STR1
		push OFFSET STR2
		push HW
		call MessageBoxA

	push -1
	call ExitProcess
	main ENDP
end main
