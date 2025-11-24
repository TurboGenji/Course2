#include "Execute.h"
#include "Error.h"

using namespace std;

AUTO::RELATION::RELATION(char c, short ns) {
	this->part = c;
	this->nnode = ns;
}
AUTO::RELATION::RELATION() {
	this->part = '\0';
	this->nnode = NULL;
}

AUTO::NODE::NODE() {
	this->n_relation = 0;
	this->relations = nullptr;
}
AUTO::NODE::NODE(short n, RELATION rel, ...) {
	this->relations = new RELATION[this->n_relation = n];
	RELATION* temp = &rel;
	for (int i = 0; i < this->n_relation; i++, temp++)
		this->relations[i] = *temp;
}

AUTO::FST::FST(short ns, NODE n, ...) {
	NODE* temp = &n;
	this->nodes = new NODE[this->nstates = ns];
	for (int i = 0; i < this->nstates; i++, temp++)
		this->nodes[i] = *temp;
}

bool AUTO::RELATION::isEmpty() {
	if (this->part == '\0') return true;
	return false;
}


bool AUTO::execute(char* string,AUTO::FST& fst) {
	int where = 0;
	int d = 0;
	while (where != fst.nstates) {
		if (string[d] == '\0') return false;
		bool once = false;
		int i = 0;
		for (; i < fst.nodes[where].n_relation && !once; i++)
			once = string[d] == fst.nodes[where].relations[i].part;
		if (!once) return false;
		i--;
		where = fst.nodes[where].relations[i].nnode;
		d++;
	}
	return true;
}