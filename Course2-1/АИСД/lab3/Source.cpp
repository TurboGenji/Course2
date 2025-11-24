#include <iostream>

struct relations {
	int weight;
	int whereTo;
	relations() {
		weight = 0;
		whereTo = 0;
	}
};

class graph {
public:
	relations rels[9][3];
	void connectTo(int i, int* first = nullptr, int* second = nullptr, int* third = nullptr) {
		if (first[1] != 0){
			rels[i][0].weight = first[0];
			rels[i][0].whereTo = first[1];
		}
		else {
			rels[i][0].weight = 0;
			rels[i][0].whereTo = 0;
		}
		if (second[1] != 0)
		{
			rels[i][1].weight = second[0];
			rels[i][1].whereTo = second[1];
		}
		else {
			rels[i][1].weight = 0;
			rels[i][1].whereTo = 0;
		}
		if (third[1] != 0) {
			rels[i][2].weight = third[0];
			rels[i][2].whereTo = third[1];
		}
		else {
			rels[i][2].weight = 0;
			rels[i][2].whereTo = 0;
		}
	}
};

int result[9] = {999, 999, 999, 999, 999, 999, 999, 999, 999};

static void Deicstra(graph gr, int where) {
	int checked[9];
	int manyChecked = 0;
	int completed = 0;
	result[--where] = 0;
	while (true) {
		for (int i = 0; i < 3 && gr.rels[where][i].whereTo != 0; i++)
			if (result[where] + gr.rels[where][i].weight < result[gr.rels[where][i].whereTo - 1])
			{
				if (result[gr.rels[where][i].whereTo - 1] == 999) completed++;
				result[gr.rels[where][i].whereTo - 1] = result[where] + gr.rels[where][i].weight;
			}
		checked[manyChecked++] = where;
		int which = 0;
		for (int i = 0 ; i < 3 && gr.rels[where][i].whereTo != 0; i++)
			for (int i = 0; i < manyChecked; i++) 
				if (gr.rels[where][which].whereTo - 1 == checked[i])
				{
					which++;
					break;
				}
		if (which == 3 || completed == 8) return;
		int min = gr.rels[where][which].whereTo - 1;
		for (int i = min + 1; i < 3 && gr.rels[where][i].whereTo != 0; i++)
		{
			bool check = false;
			for (int d = 0; d < manyChecked && !check; d++)
				check = result[gr.rels[where][i].whereTo - 1] == checked[d];
			if (result[min] > result[gr.rels[where][i].whereTo - 1] && check)
				min = gr.rels[where][i].whereTo - 1;
		}
		where = min;
	}
}

int main() {
	graph hi;
	setlocale(LC_ALL, "ru");
	int connections[9][3][2] = {
		{
			{7, 2}, {10, 4}, {0,0}
		},
		{
			{7, 1}, {27, 3}, {9, 5}
},
		{
			{27,2}, {15, 9}, {0,0}
			},
		{
			{10,1}, {8, 5}, {31, 7}
},
		{
			{8, 4}, {9, 2}, {11, 6}
},
		{
			{11,5}, {15, 9}, {17, 8}
},
		{
			{31,4}, {32, 8}, {0,0}
},
		{
			{32,7}, {17, 6}, {21,9}
},
		{
			{15, 3}, {15, 6}, {21, 8}
}
	};
	for (int i = 0; i < 9; i++)
		hi.connectTo(i, connections[i][0], connections[i][1], connections[i][2]);
	std::cout << "С какой вершины начнем?\n";
	int d;
	std::cin >> d;
	Deicstra(hi, d);
	for (int i = 0; i < 9; i++) {
		if (i != d - 1)
		std::cout << "Из вершины " << d << " в " << i + 1 << " кратчайший путь: " << result[i] << std::endl;
	}
}