#pragma once
#include "LT.h"
#include "IT.h"
#include "Polka.h"
#include <sstream>
#include <fstream>
#define EXTERN() "includelib \"C:\\BELSTU\\Course2-1\\LibForCourse\\ExtraLib.lib\"" << '\n' << "lexequal proto :dword, :dword\n" << "random proto\n"
#define START() ".586p\n" << ".model flat, stdcall\n" << "includelib kernel32.lib\n" << "ExitProcess proto :dword\n" <<\
"includelib libucrt.lib\n" << "includelib \"C:\\BELSTU\\Course2-1\\LibForCourse\\IOLib.lib\"" << '\n'\
<< "print proto :dword\n" << "read proto\n" << "init_console proto\n"
#define ADDLIB(s) "includelib " << s << '\n'
#define FUNCPROC(s) s << " proc "
#define ARGUMENT(s,d) s << " : " << d
#define DECLARE(s, d, a) s << ' ' << d << ' ' << a << '\n'
#define FUNCEND(s) "xor eax, eax\n" << "ret\n" << s << " endp\n"
#define MAIN() "main proc\n" << "call init_console\n"
#define MAINENPD() "push -1\n" << "call ExitProcess\n" << "main endp\n"
#define END() "end main"
#define CALL(s) "call " << s << '\n'
#define TAKEOUT "pop ebx\n" << "pop eax\n"
#define TAKEOUTREV "pop eax\n" << "pop ebx\n"
#define PUSH(s) "push " << s << '\n'
#define PUSHSTR(s) "push offset " << s << '\n'
#define ADD(s) s << "add eax, ebx\n" << "push eax\n"
#define SUB(s) s << "sub eax, ebx\n" << "push eax\n"
#define MUL(s) s << "mul ebx\n" << "push eax\n"
#define DIV(s, d) s << "cmp ebx, 0\n" << "je dividebyzero" << d << '\n' << "div ebx\n" << "push eax\n" << "xor edx, edx\n"
#define REMDIV(s, d) s <<  "cmp ebx, 0\n"  << "je dividebyzero" << d << '\n' << "div ebx\n" << "push edx\n" << "xor edx, edx\n"
#define SENTENCEEND() "pop eax\n"
#define MOV(s) "movzx eax, " << s << '\n';
#define EQUAL(s,d) "mov " << s << ", " << d << '\n'
#define RETURN(d,s) "mov" << d << " eax, " << s << "\nret\n"
#define PRINT(s) "push eax\ncall print\n"
#define READ(s) "call read\n" << "mov " << s << ", eax\n"
namespace Generate {
	struct Generator {
		int sentenceN = 0;
		LT::LexTable lexs;
		Polska::Polska sentences;
		TI::IdTable ids;
		std::ofstream output;
		Generator(LT::LexTable&, Polska::Polska&, TI::IdTable&, wchar_t out[]);
		void generate();
		void sentenceDrop();
		void cycle(bool end, int pos = -1);
		int cycleCount = 0;
	};
}