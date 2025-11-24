#include "Graibach.h"
#include <sstream>
#include <iomanip>
#include <Windows.h>


int getYcoord() {
	CONSOLE_SCREEN_BUFFER_INFO info_y;
	GetConsoleScreenBufferInfo(GetStdHandle(STD_OUTPUT_HANDLE), &info_y);
	return info_y.dwCursorPosition.Y;
}
void set(int x, int y) {
	COORD c = { x, getYcoord() - y};
	SetConsoleCursorPosition(GetStdHandle(STD_OUTPUT_HANDLE), c);
}


GRB::Rule::Chain::Chain(short psize, GRBALPHPABET s ...) {

	this->size = psize;
	if (this->size == 0) 
	{
		this->nt = new GRBALPHPABET;
		*this->nt = s;
		return;
	}
	this->nt = new GRBALPHPABET[this->size];
	GRBALPHPABET* temp = &s;
	for (int i = 0; i < this->size; i++)
	{
		this->nt[i] = *temp;
		temp += 2;
	}
}
char* GRB::Rule::Chain::GetCChain(char* b) {
	for (int i = 0; i < this->size; i++) {
		b[i] = nt[i];
		b[i + 1] = '\0';
	}
	if (this->size == 0) *b = '\0';
	return b;
}
GRB::Rule::Rule(GRBALPHPABET pnn, int iderror, short psize, Chain c ...) {
	this->nn = pnn;
	this->iderror = iderror;
	this->size = psize;
	this->chains = new Chain[this->size];
	Chain* temp = &c;
	for (int i = 0; i < this->size; i++) {
		this->chains[i] = *temp;
		temp += 1;
	}
}
char* GRB::Rule::getCRule(char* b, short nchain) {
	std::string ptr = "->";
	char buf[255];
	b[0] = GRB::Rule::Chain::N(this->nn);
	for (int i = 1; i < 3; i++) {
		b[i] = ptr[i - 1];
	}
	this->chains[nchain].GetCChain(buf);
	for (int i = 0; i < strlen(buf) + 1; i++) b[3 + i] = GRB::Rule::Chain::isN(buf[i])? -buf[i] : buf[i];
	return b;
}

GRB::Greibach::Greibach(GRBALPHPABET pstartN, GRBALPHPABET pstbottomT, short psize, Rule r ...) {
	this->size = psize;
	this->startN = pstartN;
	this->stbottomT = pstbottomT;
	Rule* temp = &r;
	this->rules = new Rule[this->size];
	for (int i = 0; i < this->size; i++) {
		this->rules[i] = *temp;
		temp++;
	}
}
short GRB::Rule::getNextChain(GRBALPHPABET t, Chain& pchain, short j) {
	for (int i = j; i < this->size; i++) {
		if (this->chains[i].nt[0] == t)
		{
			pchain = this->chains[i];
			return i;
		}
	}
	return -1;
}

short GRB::Greibach::getRule(GRBALPHPABET pnn, GRB::Rule& prule) {
	for (int i = 0; i < this->size; i++)
		if (this->rules[i].nn == pnn) {
			prule = this->rules[i];
			return i;
		}
	return -1;
}

GRB::Rule GRB::Greibach::getRule(short n) {
	return n < this->size?this->rules[n]:Rule();
}

MFST::mfstState::mfstState() {
	this->lenta_position = 0;
	this->nrulechain = 0;
}
MFST::mfstState::mfstState(short position, MFSTSTACK pst, short pnrulechain, short nrule) {
	this->lenta_position = position;
	this->nrulechain = pnrulechain;
	this->nrule = nrule;
	short* temp = new short[pst.size()];
	int i = 0;
	while (!pst.empty()) {
		temp[i++] = pst.top();
		pst.pop();
	}
	for (int d = i - 1; d >= 0; d--)
	{
		pst.push(temp[d]);
		this->st.push(temp[d]);
	}
	delete[] temp;
}
MFST::MFST::mfstDiagnosis::mfstDiagnosis() {
	this->lenta_position = -1;
	this->nrule = 0;
	this->nrule_chain = 0;
	this->rc_step = MFST::NS_OK;
}

MFST::MFST::mfstDiagnosis::mfstDiagnosis(short plenta_position, RC_STEP rc_step, short pnrule, short pnrule_chain) {
	this->lenta_position = plenta_position;
	this->rc_step = rc_step;
	this->nrule = pnrule;
	this->nrule_chain = pnrule_chain;
}
MFST::MFST::MFST() {
	this->max_position = 0;
	this->lenta_position = 0;
	this->nrule = 0;
	this->nrulechain = 0;
	this->lenta_size = 0;
	this->grebach = GRB::Greibach();
	this->lex = LT::LexTable();
	this->lenta = new GRBALPHPABET[LT_MAXSIZE];
	this->st.push(this->grebach.stbottomT);
	this->st.push(this->grebach.startN);
}
MFST::MFST::MFST(LT::LexTable plexm, GRB::Greibach pgrebach) {
	this->lex = plexm;
	this->max_position = 0;
	this->grebach = pgrebach;
	this->lenta_position = 0;
	this->lenta_size = 0;
	this->nrule = 0;
	this->nrulechain = 0;
	this->lenta = new GRBALPHPABET[LT_MAXSIZE];
	this->st.push(this->grebach.stbottomT);
	this->st.push(this->grebach.startN);
}

char* MFST::MFST::getCSt(char* buf) {
	int size = st.size();
	char* temp = new char[size];
	for (int i = 0; i < size; i++) {
		buf[i] = GRB::Rule::Chain::isT(this->st.top())? this->st.top() : -this->st.top();
		buf[i + 1] = '\0';
		temp[i] = this->st.top();
		st.pop();
	}
	for (int i = size - 1, d = 0; i >= 0; i--, d++) st.push(temp[i]);
	delete[] temp;
	return buf;
 }
char* MFST::MFST::getCLenta(char* buf, short pos, short n) {
	for (int i = 0; i < n && pos + i < this->lenta_size; i++) {
		buf[i] = this->lenta[pos + i];
		buf[i + 1] = '\0';
	}
	return buf;
}
bool MFST::MFST::savestate() {
	mfstState temp = mfstState(this->lenta_position, this->st, this->nrulechain, this->nrule);
	storestate.push(temp);
	return true;
}
bool MFST::MFST::reststate() {
	if (this->storestate.size() == 0) return false;
	mfstState temp = storestate.top();
	GRB::Rule toWork;
	bool stop;
	if (stop = this->diagnosis[0].rc_step == NS_NORULECHAIN) {
 		GRBALPHPABET forget = this->st.top();
		while (temp.st.top() == forget && !this->storestate.empty())
		{
			this->storestate.pop();
			if (this->storestate.size() == 0) return 0;
			temp = storestate.top();
		}
		
		this->nrule = this->grebach.getRule(temp.st.top(), toWork);
		if (this->nrule == 0) for (int i = 0; i < MFST_DIAGN_NUMBER - 1; i++)
		{
			this->diagnosis[i + 1] = this->diagnosis[i];
			this->diagnosis[i] = mfstDiagnosis();
		};
	}
	this->lenta_position = temp.lenta_position;
	this->nrulechain = temp.nrulechain;
	short* t = new short[temp.st.size()];
	int ind = 0;
	while (!temp.st.empty()) {
		t[ind++] = temp.st.top();
		temp.st.pop();
	}
	while (!this->st.empty()) this->st.pop();
	for (; ind > 0;) this->st.push(t[--ind]);
	
	if (!stop) storestate.pop();
	delete[] t;
	return true;
}
bool MFST::MFST::push_chain(GRB::Rule::Chain chain) {
	for (int i = 0; i < chain.size; i++) {
		this->lenta[this->lenta_position++] = chain.nt[i];
	}
	return true;
}

char* MFST::MFST::getDiagnosis(short n, char* buf) {
	std::stringstream temp;
	char buff[255];
	if (n == 0) {
		temp << this->grebach.rules[this->nrule].getCRule(buff, this->nrulechain);
	}
	if (n == 1) {
		switch (this->diagnosis[0].rc_step) {
		case NS_OK:temp << "NS_OK";
			break;
		case NS_NORULE: temp << "NS_NORULE";
			break;
		case NS_NORULECHAIN: temp << "NS_NORULECHAIN";
			break;
		case NS_ERROR: temp << "NS_ERROR";
			break;
		case TS_OK: temp << "TS_OK";
			break;
		case TS_NOK: temp << "TS_NOK";
			break;
		case LENTA_END: temp << "LENTA_END";
			break;
		case SURPRISE: temp << "SURPRISE";
			break;
		}
	}
	std::string res = temp.str();
	for (int i = 0; i < res.size(); i++)
	{
		buf[i] = res[i];
		buf[i + 1] = '\0';
	}
	return buf;
}


MFST::MFST::RC_STEP MFST::MFST::step() {
	if (this->st.top() == this->grebach.stbottomT && this->lenta_position == this->lenta_size) return LENTA_END;
	if (GRB::Rule::Chain::isT(this->st.top())) return this->st.top() == this->lenta[this->lenta_position]?TS_OK : TS_NOK;
	GRB::Rule tempR;
	GRB::Rule::Chain tempC;
	short nrule = this->grebach.getRule(this->st.top(), tempR);
	if (nrule == -1) return NS_NORULE;
	bool repeats = false;
	bool nochain = false;
	int whereRepeats = 0;
	for (; whereRepeats < MFST_DIAGN_NUMBER && !repeats && !nochain; whereRepeats++)
	{
		repeats = this->lenta_position == this->diagnosis[whereRepeats].lenta_position && this->diagnosis[whereRepeats].nrule == nrule && this->diagnosis[whereRepeats].rc_step != TS_NOK;
		nochain = this->diagnosis[whereRepeats].rc_step == NS_NORULECHAIN;
	}
	whereRepeats--;
	this->nrulechain = tempR.getNextChain(this->lex.table[this->lenta_position].lexema[0], tempC,
		(nrule == this->nrule && repeats) ?
		this->diagnosis[whereRepeats].nrule_chain + 1 : 
	nochain? this->nrulechain + 1: 0);
	if (nochain) this->diagnosis[whereRepeats] = mfstDiagnosis();
	this->nrule = nrule;
	if (this->nrulechain == -1) return NS_NORULECHAIN;
	return NS_OK;
}

#define visual std::cout << this->lenta_position;\
	set(5, 0);\
	std::cout << "="

bool MFST::MFST::start() {
	char buf[255];
	this->lex.table[this->lex.size] = LT::Entry('$', 0, -1);
	std::cout << "Шаг";
	set(5, 0);
	std::cout << "=";
	set(10, 0);
	std::cout << "Правило";
	set(40, 0);
	std::cout << "Входная лента";
	set(80, 0);
	std::cout << "Стек\n";
	
	for (int i = 0; i < this->lex.size; i++)
		this->lenta[this->lenta_size++] = this->lex.table[i].lexema[0];
	
	while (this->lenta_position != this->lenta_size) {
		visual;
		set(40, 0);
		std::cout << this->getCLenta(buf, this->lenta_position);
		set(80, 0);
		std::cout << this->getCSt(buf);
		RC_STEP temp = this->step();
		
		if (this->diagnosis[0].rc_step == NS_NORULE) return false;
		if (temp != TS_OK)
		{
			for (int i = MFST_DIAGN_NUMBER - 1; i > 0; i--) this->diagnosis[i] = this->diagnosis[i - 1];
			this->diagnosis[0] = mfstDiagnosis(this->lenta_position, temp, this->nrule, this->nrulechain);
		}
		if (this->diagnosis[0].rc_step != NS_OK && this->diagnosis[0].rc_step != TS_OK)
		{
			set(10, 0);
			std::cout << this->getDiagnosis(1, buf) << std::endl;
			if (!this->reststate()) return false;
			visual;
			set(10, 0);
			std::cout << "RESTSTATE\n";
			continue;
		}
		if (temp > NS_OK)
		{
			this->lenta_position++;
			this->lenta_position > this->max_position ? this->max_position = this->lenta_position : 1;
			this->st.pop();
			std::cout << std::endl;
			continue;
		}
		if (this->diagnosis[0].rc_step == NS_OK)
		{
			set(10, 0);
			std::cout << this->getDiagnosis(0, buf) << std::endl;
			visual;
			set(10, 0);
			std::cout << "SAVESTATE";
			set(40, 0);
			this->savestate();
			std::cout << this->storestate.size(); 
			this->grebach.rules[this->nrule].chains[this->nrulechain].GetCChain(buf);
			this->st.pop();
			for (int i = strlen(buf) - 1; i >= 0; i--) this->st.push(buf[i]);
			std::cout << std::endl;
		}
	}
	return true;
}