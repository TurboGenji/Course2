#define _WINSOCK_DEPRECATED_NO_WARNINGS

#include <iostream>
#include <winsock2.h>
#include <iphlpapi.h>
#include <icmpapi.h>
#include <IPExport.h>
#include <string.h>
#include <conio.h>
#include <iomanip>
#include <stdio.h>

#pragma comment(lib, "iphlpapi.lib")
#pragma comment(lib, "ws2_32.lib")

#define IP_STATUS_BASE 11000
#define IP_SUCCESS 0
#define IP_DEST_NET_UNREACHABLE 11002
#define IP_DEST_HOST_UNREACHABLE 11003
#define IP_DEST_PROT_UNREACHABLE 11004
#define IP_DEST_PORT_UNREACHABLE 11005
#define IP_REQ_TIMED_OUT 11010
#define IP_BAD_REQ 11011
#define IP_BAD_ROUTE 11012
#define IP_TTL_EXPIRED_TRANSIT 11013 

using namespace std;
void Ping(const char* cHost,
	unsigned int Timeout,
	unsigned int RequestCount) {


	// Создать файл сервиса
	HANDLE hIP = IcmpCreateFile();
	if (hIP == INVALID_HANDLE_VALUE) {
		WSACleanup();
		return;
	}

	char SendData[32] = "Data for ping";//буфер для передачи
	int LostPacketsCount = 0; // кол-во потерянных пакетов
	unsigned int MaxMS = 0;// максимальное время ответа (мс)
	int MinMS = -1; // минимальное время ответа (мс)
	// Выделяем память под пакет – буфер ответа

	PICMP_ECHO_REPLY pIpe =
		(PICMP_ECHO_REPLY)GlobalAlloc(GHND,
			sizeof(ICMP_ECHO_REPLY)
			+ sizeof(SendData));
	if (pIpe == 0) {
		IcmpCloseHandle(hIP);
		WSACleanup();
		return;
	}
	pIpe->Data = SendData;
	pIpe->DataSize = sizeof(SendData);
	unsigned long ipaddr = inet_addr(cHost);

	IP_OPTION_INFORMATION option = { 255, 0, 0, 0, 0 };

	typedef struct {
		unsigned char Ttl; //время доставки
		unsigned char Tos; //тип сервиса
		unsigned char Flags; //флаги IP заголовка
		unsigned char OptionsSize;
		//размер опций в байтах
		unsigned char* OptionsData;
		//указатель на опции
	} IP_OPTION_INFORMATION, * PMP_OPTION_INFORMATION;

	DWORD IcmpSendEcho
	(
		__in HANDLE IcmpHandle,
		//дискриптор, полученный
	   //функцией IcmpCreateFile
		__in IPAddr DestinationAddress,
		//IP адрес запроса
		__in LPVOID RequestData,
		//указатель на буфер эхо-запроса
		__in WORD RequestSize,
		//размер буфера эхо-запроса
		__in PIP_OPTION_INFORMATION RequestOptions,
		//указатель на структуру с опциями запроса
		__inout LPVOID ReplyBuffer,
		//указатель на буфер эхо-ответа
		__in DWORD ReplySize,
		//размер буфера эхо-ответа
		__in DWORD Timeout
		//таймаут в миллисекундах
	);

	for (unsigned int c = 0; c < RequestCount; c++) {
		int dwStatus = IcmpSendEcho(hIP,
			ipaddr,
			SendData,
			sizeof(SendData),
			&option,
			pIpe,
			sizeof(ICMP_ECHO_REPLY) +
			sizeof(SendData),
			Timeout);
		if (dwStatus > 0) {
			for (int i = 0; i < dwStatus; i++) {
				unsigned char* pIpPtr =
					(unsigned char*)&pIpe->Address;
				std::cout << "Ответ от " << (int)*(pIpPtr)
					<< "." << (int)*(pIpPtr + 1)
					<< "." << (int)*(pIpPtr + 2)
					<< "." << (int)*(pIpPtr + 3)
					<< ": число байт = " << pIpe->DataSize
					<< " время = " << pIpe->RoundTripTime
					<< "мс TTL = " << (int)pIpe->Options.Ttl;
				MaxMS = (MaxMS > pIpe->RoundTripTime) ?
					MaxMS : pIpe->RoundTripTime;
				MinMS = (MinMS < (int)pIpe->RoundTripTime
					&& MinMS >= 0) ?
					MinMS : pIpe->RoundTripTime;
				std::cout << endl;
			}
		}
		else {
			if (pIpe->Status) {
				LostPacketsCount++;
				switch (pIpe->Status) {
				case IP_DEST_NET_UNREACHABLE:
				case IP_DEST_HOST_UNREACHABLE:
				case IP_DEST_PROT_UNREACHABLE:
				case IP_DEST_PORT_UNREACHABLE:
					std::cout << "Remote host may be down." << endl;
					break;
				case IP_REQ_TIMED_OUT:
					std::cout << "Request timed out." << endl;
					break;
				case IP_TTL_EXPIRED_TRANSIT:
					std::cout << "TTL expired in transit." << endl;
					break;
				default:
					std::cout << "Error code: %ld"
						<< pIpe->Status << endl;
					break;
				}
			}
		}
		std::cout << ": число байт = " << pIpe->DataSize
			<< " время = " << pIpe->RoundTripTime
			<< "мс TTL = " << (int)pIpe->Options.Ttl;
		MaxMS = (MaxMS > pIpe->RoundTripTime) ?
			MaxMS : pIpe->RoundTripTime;
		MinMS = (MinMS < (int)pIpe->RoundTripTime
			&& MinMS >= 0) ?
			MinMS : pIpe->RoundTripTime;
		std::cout << endl;
	}

	typedef struct icmp_echo_reply
	{
		IPAddr Address;
		// адрес ответившего узла
		ULONG Status;
		// статус ответа
		ULONG RoundTripTime;
		// время прохождения запроса в мс
		USHORT DataSize;
		// размер данных ответа
		USHORT Reserved;
		// зарезервировано
		PVOID Data;
		// указатель на данные ответа
		struct IP_OPTION_INFORMATION& Options;
		// опции ответа
	} ICMP_ECHO_REPLY, * PICMP_ECHO_REPLY;
	IcmpCloseHandle(hIP);
	WSACleanup();

	if (MinMS < 0) MinMS = 0;
	unsigned char* pByte = (unsigned char*)&pIpe->Address;
	std::cout << "Статистика Ping "
		<< (int)*(pByte)
		<< "." << (int)*(pByte + 1)
		<< "." << (int)*(pByte + 2)
		<< "." << (int)*(pByte + 3) << endl;
	std::cout << "\tПакетов: отправлено = " << RequestCount
		<< ", получено = "
		<< RequestCount - LostPacketsCount
		<< ", потеряно = " << LostPacketsCount
		<< "<" << (int)(100 / (float)RequestCount) *
		LostPacketsCount
		<< " % потерь>, " << endl;
	std::cout << "Приблизительное время приема-передачи:"
		<< endl << "Минимальное = " << MinMS
		<< "мс, Максимальное = " << MaxMS
		<< "мс, Среднее = " << (MaxMS + MinMS) / 2
		<< "мс" << endl;

}

int main(int argc, char** argv)
{
	setlocale(LC_ALL, "RUS");
	Ping("8.8.8.8", 160, 5);
	getchar();
	return 0;
}