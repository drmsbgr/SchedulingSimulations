# .NET ile CPU Scheduler Simulation

**Bu projede CPU'nun süreçleri zamanlama algoritmaları test edilmiştir.**

# Algoritmalar (\* eklenecek)

- FCFS
- SJF(Preemptive)
- SJF(Non-Preemptive)
- Round Robin\*
- Priority\*

# Yapı

**Process.cs** sürecin temel özelliklerini içerir:

- Süreç Adı
- Süreç Çalışma Süresi
- Süreç Öncelik Numarası
- ...

**ProcessInfo.cs** Schedule operasyonu için kullanılan yapı. **Process** sınıfından kalıtılır.

- Ek olarak ArrivalTime özelliği içerir. (Sürecin işlemciye gelme süresi. Dispatch işlemleri hariç.)

**Scheduler** sınıfı içeriğinde soyut nesneleri tutar.

- SchedulerName
- Schedule()

**Scheduler**'dan kalıtılan sınıfların schedule metodu ile kendisine verilen **ProcessInfo**'ları zamanlayarak _Süreç - BaşlamaZamanı - BitmeZamanı_ formatında çıktılar üretir.
