#pragma once
#include <iostream>
#define LEXEMA_FIXSIZE 1
#define LT_MAXSIZE 4096
#define LT_TI_NULLIDX 0xffffffff
#define LEX_INTEGER 't'
#define LEX_STRING 't'
#define LEX_ID 'i'
#define LEX_LITERAL 'l'
#define LEX_FUNCTION 'f'
#define LEX_DECLARE 'd'
#define LEX_RETURN 'r'
#define LEX_PRINT 'p'
#define LEX_SEMICOLON ';'
#define LEX_COMMA ','
#define LEX_LEFTBRACE '{'
#define LEX_RIGHTBRACE '}'
#define LEX_LEFTHESIS '('
#define LEX_RIGHTHESIS ')'
#define LEX_PLUS 'v'
#define LEX_MINUS 'v'
#define LEX_REMDIVIDE 'v'
#define LEX_STAR 'v'
#define LEX_DIRSLASH 'v'
#define LEX_EQUAL '='
#define LEX_MAIN 'm'
#define LEX_EXTERN 'e'
#define LEX_RUNE 't'
#define LEX_BOOL 't'
#define LEX_CYCLE 'k'
#define LEX_MORE 'h'
#define LEX_LESS 'h'
#define LEX_EQUALS 'h'
#define LEX_NOTEQUAL 'h'
#define LEX_MOREEQUAL 'h'
#define LEX_LESSEQUAL 'h'
#define LEX_LISTEN 'b'

namespace LT {
	struct Entry {
		char lexema[LEXEMA_FIXSIZE];
		int sn;
		int idxTI;
		Entry(char, int, int);
		Entry();
	};

	struct LexTable {
		int maxsize;
		int size;
		Entry* table;
		char* operator [] (int i);
	};
	LexTable Create(int n);

	void Add(LexTable&, Entry entry);

	Entry GetEntry(LexTable& lextable, int n);
}