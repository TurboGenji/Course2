#include "LT.h"
using namespace LT;

LexTable LT::Create(int n) {
	LexTable temp;
	temp.size = 0;
	temp.table = new Entry[n];
	temp.maxsize = n;
	return temp;
}

void LT::Add(LexTable& lextable, Entry entry) {
	if (lextable.size < lextable.maxsize)
		lextable.table[lextable.size++] = entry;
}

LT::Entry LT::GetEntry(LT::LexTable& lextable, int n) {
	if (n < lextable.size)
		return lextable.table[n];
	else
		return lextable.table[lextable.size - 1];
}
Entry::Entry(char c, int id, int idx) {
	this->sn = id;
	this->idxTI = idx;
	this->lexema[0] = c;
	this->lexema[1] = '\0';
}
Entry::Entry() {
	this->sn = -1;
	this->idxTI = LT_TI_NULLIDX;
	this->lexema[0] = '\0';
}
