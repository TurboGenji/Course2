#pragma once
#define ID_MAXSIZE 10
#define TI_MAXSIZE 4096
#define TI_INT_DEFAULT 0x00000000
#define TI_STR_DEFAULT 0x00
#define TI_NULLIDX     0xffffffff
#define TI_STR_MAXSIZE 255
#include "Error.h"
#include "In.h"

namespace TI {
	enum IDATATYPE { INT = 1, STR, RUNE, BOOL };
	enum IDTYPE { V = 1, F = 2, P = 3, L = 4 };
	enum NUMBTYPE { DEC = 0, SIX, BIT };

	struct Entry {
		int idxfirstLE;
		char id[ID_MAXSIZE + 5];
		IDATATYPE iddatatype;
		IDTYPE idtype;
		union val {
			struct {
				NUMBTYPE type;
				char str[TI_STR_MAXSIZE - 6];
				int value;
			} vint;
			struct {
				char len;
				char str[TI_STR_MAXSIZE - 1];
			} vstr;                                                                      
			struct parms {
				bool externed;
				char amount;
				IDATATYPE args[20];
			} vparms;
			char vchar;
			bool vbool;
		} value;
		int idSize();
	};
	struct IdTable {
		int maxsize;
		int size;
		Entry* table;
	};
	IdTable Create(int i);
	void Add(IdTable& table, Entry entry);
	Entry GetEntry(IdTable& table, int n);
	int IsId(IdTable& table, char* id, int func, bool find = true);
	int IsId(IdTable& table, char* id);
	IDTYPE IdType(int wall, In::IN in);
	IDATATYPE DataType(int place1, int place2, char* line, In::IN in);
	IDATATYPE DataType(char* line, In::IN in);
	IDATATYPE DataType(char* line);
	void AddValue(TI::IdTable ti, Entry* entry, char* value, int func, int lines, int col);
	Entry CreateEntry(int position, char* name, IDATATYPE type, IDTYPE ttype, char* value, int func, IdTable table, In::IN in);
}
