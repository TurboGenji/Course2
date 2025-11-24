.586P
.MODEL FLAT, STDCALL
includelib kernel32.lib

ExitProcess PROTO : DWORD
MessageBoxA PROTO : DWORD, : DWORD, : DWORD, : DWORD

.STACK 4096

.CONST

.DATA
MB_OK EQU 0
STR1 DB "Моя первая программа", 0
STR2 DB "Привет всем!", 0
HW DD ?

.Code

main PROC
	START:
		push MB_OK
		psuh OFFSET STR1
		push OFFSET STR2
		push HW
		CALL MessageBoxA

		INVOKE MessageBoxA, HW, OFFSET STR1, OFFSET STR2, MB_OK
	push -1
	call ExitProcess
main ENDP
end main