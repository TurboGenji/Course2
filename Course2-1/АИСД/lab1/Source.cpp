#include <iostream>
using namespace std;
void tower_of_hanoi(int num, const char* source, const char* dest, const char* helper) {
    if (num == 1) {
        cout << " Переместить диск 1 с " << source << " на башню " << dest << endl;
        return;
    }
    tower_of_hanoi(num - 1, source, helper, dest);
    cout << " Переместить диск " << num << " с башни " << source << " на башню " << dest << endl;
    tower_of_hanoi(num - 1, helper, dest, source);
}
int main() {
    setlocale(LC_ALL, "ru");
    cout << "Введите сколько будет дисков:\n";
    int num;
    cin >> num;
    if (num < 1) {
        cout << "Число дисков не может быть меньше 1";
        exit(0);
    }
    int lol[2];
    cout << "Введите с какого на какой столбец: \n";
    for (int i = 0; i < 2; i++)
    {
        cin >> lol[i];
        if (lol[i] < 1 || lol[i] > 3) {
            cout << "Несуществующий столбец";
            exit(0);
        }
        lol[i]--;
    }
    printf("Последовательность решения:\n");
    const char* types[3] = { "I" , "II", "III" };
    tower_of_hanoi(num, types[lol[0]], types[lol[1]], types[3 - (lol[0] + lol[1])]);
    return 0;
}