using System;
Console.OutputEncoding = Console.InputEncoding = System.Text.Encoding.UTF8;
//1.E - mail ünvanının yoxlanılması;
//İstifadəçidən e-mail ünvanı daxil etməsini istəyin. Ünvanın @ simvolunu ehtiva
//etdiyini və .com ilə bitdiyini yoxlayın.

//1
//Console.Write("E-mail daxil edin: ");
//string email = Console.ReadLine().ToLower();       //string email = Console.ReadLine();//email = email.ToLower();
//if (email.Contains("@") && email.EndsWith(".com"))
//{
//    Console.WriteLine("E-mail düzgündür");
//}
//else
//{
//    Console.WriteLine("E-mail düzgün deyil");
//}

//2.Cümlədə müəyyən sözün dəyişdirilməsi
//İstifadəçidən cümlə və dəyişdiriləcək söz daxil etməsini istəyin. Həmin sözün bütün
//uyğun hissələrini başqa sözlə əvəz edin.

//2
//Console.Write("Cümləni daxil edin: ");
//string cumle = Console.ReadLine();

//Console.Write("Dəyişdiriləcək söz: ");
//string kohne = Console.ReadLine();

//Console.Write("Yeni söz: ");
//string yeni = Console.ReadLine();

//Console.WriteLine(cumle.Replace(kohne, yeni));

//3.İstifadəçi adının yaradılması
//İstifadəçidən ad və soyad daxil etməsini istəyin. Adın ilk 3 hərfini və soyadın ilk 3
//hərfini birləşdirərək kiçik hərflərlə username yaradın. Hər iki hissənin ən azı 3
//simvoldan ibarət olduğunu yoxlayın.


//3
//Console.Write("Adınızı daxil edin: ");
//string ad = Console.ReadLine().ToLower();

//Console.Write("Soyadınızı daxil edin: ");
//string soyad= Console.ReadLine().ToLower();
//if (ad.Length >= 3 && soyad.Length >= 3)
//{
//    Console.WriteLine(ad.Substring(0, 3) + soyad.Substring(0, 3)); 
//}
//else
//{
//    Console.WriteLine("Uzun ad daxil edin");
//}

//4.Massivdə təkrarlanan ədədləri müəyyən edin
//Tam ədədlərdən ibarət massiv verilir. Massivdə birdən çox rast gəlinən ədədləri
//tapın. Hər təkrarlanan ədəd nəticədə yalnız bir dəfə göstərilməlidir.


//4
//int[] arr = { 3, 7, 3, 9, 7, 5, 3 };

//for (int i = 0; i < arr.Length; i++)
//{
//    if (Array.IndexOf(arr, arr[i]) == i && Array.LastIndexOf(arr, arr[i]) != i)
//    {
//        Console.Write(arr[i] + " ");
//    }
//}

//5.Massivdə mənfi ədədləri sıfırlayın
//Tam ədədlərdən ibarət massiv verilir. Massivdəki bütün mənfi ədədləri 0 ilə əvəz edin
//və yenilənmiş massivi ekrana çıxarın.

//5
//int[] arr = { 5, -3, 8, -1, 12, -7 };
//for (int i = 0; i < arr.Length; i++)
//{
//    if (arr[i] < 0)
//    {
//        arr[i] = 0;
//    }
//}

//Console.WriteLine(string.Join(", ", arr));

//6.Mətnin palindrom olub-olmadığını yoxlayın
//İstifadəçidən bir mətn daxil etməsini istəyin. Mətnin soldan sağa və sağdan sola eyni
//oxunub-oxunmadığını müəyyən edin. Böyük və kiçik hərfləri nəzərə almayın.


//6
//Console.Write("Mətn daxil edin: ");
//string metn = Console.ReadLine().ToLower();
//char[] massiv = metn.ToCharArray();
//Array.Reverse(massiv);
//string tersi = new string(massiv);

//if (metn == tersi)
//{
//    Console.WriteLine("Palindromdur");
//}
//else
//{
//    Console.WriteLine("Palindrom deyil");
//}


//7.İki massivin eyni olub - olmadığını yoxlayın
//İki tam ədəd massivi verilir. Massivlərin element sayını və elementlərin ardıcıllığını
//müqayisə edin.

//7 yol1
//int[] a = { 1, 2, 3 };
//int[] b = { 1, 2, 3 };

//string stringa = string.Join(",", a);   
//string stringb = string.Join(",", b);   

//bool same = stringa == stringb;

//yol2
//int[] x = { 1, 2, 3 };
//int[] y = { 1, 2, 3 };

//bool same = x.SequenceEqual(y);
//if (same)
//{
//    Console.WriteLine("Massivlər eynidir");
//}
//else
//{
//    Console.WriteLine("Massivlər eyni deyil");
//}

//8.Massivdəki müsbət və mənfi ədədləri ayırın
//Tam ədədlərdən ibarət massiv verilir. Müsbət ədədləri bir massivə, mənfi ədədləri
//başqa massivə yerləşdirin. Sıfır heç birinə daxil edilməməlidir.

//8
//int[] arr = { -4, 8, -2, 15, 0, -7, 3 };
//int musbetSay = 0;
//int menfiSay = 0;
//foreach (int x in arr)
//{
//    if (x > 0)
//    {
//        musbetSay++;
//    }
//    else if (x < 0)
//    {
//        menfiSay++;
//    }
//}

//int[] musbet = new int[musbetSay];
//int[] menfi = new int[menfiSay];
//int m = 0;
//int n = 0;
//foreach (int x in arr)
//{
//    if (x > 0)
//    {
//        musbet[m] = x;   
//        m++;
//    }
//    else if (x < 0)
//    {
//        menfi[n] = x;
//        n++;
//    }
//}
//Console.WriteLine("Müsbətlər: " + string.Join(", ", musbet));
//Console.WriteLine("Mənfilər: " + string.Join(", ", menfi));

//9.Massivdə bütün elementlərin şərtə uyğunluğunu yoxlayın
//Tam ədədlərdən ibarət massiv verilir. Bütün elementlərin müsbət olub-olmadığını
//yoxlayın. Əlavə olaraq massivdə ən azı bir cüt ədədin olub-olmadığını müəyyən edin.

//9
//int[] arr = { 3, 7, 12, 5, 9 };

//bool hamisiMusbet = Array.TrueForAll(arr, x => x > 0);
//Console.WriteLine($"Hamısı müsbətdir: {hamisiMusbet}");
//bool cutVar = Array.Exists(arr, x => x%2==0);
//Console.WriteLine($"Cüt ədəd var: {cutVar}");