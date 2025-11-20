using UnityEngine;
using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using Firebase.Auth;
using Firebase.Firestore;  // Ãß°¡
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class FirebaseManager : MonoBehaviour
{
    // DatabaseReference Reference;  // ÆÄÀÌ¾îº£ÀÌ½º DBÂüÁ¶ °´Ã¼(½Ç½Ã°£À¸·Î ÆÄÀÌ¾îº£ÀÌ½ºDB ÂüÁ¶ÇÒ¶§)
    FirebaseAuth auth;  // ÆÄÀÌ¾îº£ÀÌ½º ÀÎÁõ °´Ã¼
    FirebaseUser user;  // ÇöÀç ·Î±×ÀÎÇÑ »ç¿ëÀÚ °´Ã¼

    FirebaseFirestore db;  // ÆÄÀÌ¾î½ºÅä¾î DB º¯¼ö

    public GameObject NickNameSetUI;
    public InputField inputField;

    public string NickName;  // ¸®¾óÅ¸ÀÓDB¿¡ ÀúÀåµÉ ´Ð³×ÀÓ

    private void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                AppOptions appOption = new AppOptions
                {
                    ApiKey = "AIzaSyCD8-Lugw2h3Ar7Ml-8SS6hRP54LElXw-k",
                    AppId = "1:58535755454:web:5d1d767617c367596d68ef",
                    ProjectId = "photon-project1",
                    DatabaseUrl = new System.Uri("https://photon-project1-default-rtdb.firebaseio.com")
                };

                // ¾Û¿É¼Ç Ãß°¡
                FirebaseApp App = FirebaseApp.Create(appOption);

                db = FirebaseFirestore.DefaultInstance;

                // FirebaseDatabase database = FirebaseDatabase.DefaultInstance;
                // database.SetPersistenceEnabled(false);
                // Reference = database.RootReference;

                auth = FirebaseAuth.DefaultInstance;// ÆÄÀÌ¾îº£ÀÌ½º ÀÎÁõ °´Ã¼ ÃÊ±âÈ­

                // user = auth.CurrentUser;

                GuestLogin();                
                Debug.Log("Firebase ¿¬°á¿¡ ¼º°øÇß½À´Ï´Ù.");
            }
            else
            {
                Debug.LogError("Firebase ÃÊ±âÈ­¿¡ ½ÇÆÐÇß½À´Ï´Ù." + task.Exception.ToString());
            }
        });
    }  // Start()ÀÇ ³¡

    public void GuestLogin()  // »ç¿ëÀÚ ·Î±×ÀÎ
    {
        string savedUID = PlayerPrefs.GetString("FirebaseUID", "");

        if (!string.IsNullOrEmpty(savedUID))
        {
            ChekOrCreateUser(savedUID);
            return;
        }

        auth.SignInAnonymouslyAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted && task.Result != null)
            {
                user = task.Result.User;

                PlayerPrefs.SetString("FirebaseUID", user.UserId);
                PlayerPrefs.Save();

                ChekOrCreateUser(user.UserId);  // È£Ãâ
                Debug.Log("°Ô½ºÆ® ·Î±×ÀÎ ¼º°ø");
            }
            else
            {
                Debug.LogError("°Ô½ºÆ® ·Î±×ÀÎ ½ÇÆÐ!" + task.Exception);
            }
        });
    }   // GuestLogin()ÀÇ ³¡

    // ±âÁ¸ ´Ð³×ÀÓÀÌ ÀÖ´ÂÁö È®ÀÎ
    public void ChekOrCreateUser(string userID)
    {
        DocumentReference userRef = db.Collection("USERS").Document(userID);

        userRef.GetSnapshotAsync().ContinueWithOnMainThread(task =>
        {
            if(task.IsCompleted && task.Result.Exists)
            {
                if (task.Result.ContainsField("NICKNAME"))
                {
                    NickName = task.Result.GetValue<string>("NICKNAME");
                }

                Debug.Log($"±âÁ¸ »ç¿ëÀÚ ·Î±×ÀÎ : {userID}, ´Ð³×ÀÓ : {NickName}");
                SceneManager.LoadScene("Main");
            }
            else
            {
                NickNameSetUI.SetActive(true);
            }
        });
    }  // ChekOrCreateUser()ÀÇ ³¡

    // È®ÀÎ¹öÆ° Å¬¸¯½Ã ¼öÇàµÉ ³»¿ë: ´Ð³×ÀÓÀ» DB¿¡ ÀúÀå -> ¾À ÀüÈ¯
    public void SetNickName()
    {
        string nickName = inputField.text;

        // ´Ð³×ÀÓ ÀÔ·Â½Ã ¹®ÀÚ Á¦ÇÑÁ¶°Ç ¼³Á¤
        if (string.IsNullOrWhiteSpace(nickName))
        {
            Debug.LogError("´Ð³×ÀÓÀ» ÀÔ·ÂÇÏ¼¼¿ä!");
            return;
        }
        if(nickName.Length < 3|| nickName.Length > 10)
        {
            Debug.LogError("´Ð³×ÀÓÀº 3±ÛÀÚ ÀÌ»ó 10ÀÚ ÀÌÇÏ¿©¾ß ÇÕ´Ï´Ù.");
            return;
        }
        // Ã¹±ÛÀÚ°¡ ¼ýÀÚ³ª ¹®ÀÚ·Î ½ÃÀÛ, Æ¯¼ö¹®ÀÚ Á¦¿Ü
        if (!System.Text.RegularExpressions.Regex.IsMatch(nickName, "^[a-zA-Z0-9°¡-ÆR]+$"))
        {
            Debug.LogError("´Ð³×ÀÓ¿¡ Æ¯¼ö¹®ÀÚ´Â »ç¿ëÇÒ ¼ö ¾ø½À´Ï´Ù!");
            return;
        }

        CheckNicknameExists(nickName, exists =>
        {
            if (exists)
            {
                Debug.LogError("ÀÌ¹Ì Á¸ÀçÇÏ´Â ´Ð³×ÀÓÀÔ´Ï´Ù.");
            }
            else
            {
                // ÆÄÀÌ¾î½ºÅä¾î DB¿¡ ´Ð³×ÀÓ ÀúÀå
                SaveNicknameToFirestore(nickName);
            }

        });

    }  // SetNickName()ÀÇ ³¡

    // ÆÄÀÌ¾î½ºÅä¾î¿¡¼­ ´Ð³×ÀÓ Áßº¹ È®ÀÎ
    void CheckNicknameExists(string nickName, System.Action<bool> callback)
    {
        db.Collection("USERS")
            .WhereEqualTo("NICKNAME", nickName)
            .Limit(1)
            .GetSnapshotAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCompleted && task.Result.Count > 0)
                {
                    callback.Invoke(true);
                }
                else
                {
                    callback.Invoke(false);
                }
            });
    }

    void SaveNicknameToFirestore(string nickName)
    {
        DocumentReference userRef = db.Collection("USERS").Document(user.UserId);

        // µñ¼Å³Ê¸®·Î ´Ð³×ÀÓ°ú ´Ð³×ÀÓÀÌ »ý¼ºµÈ ½Ã°£À» ÀúÀå
        Dictionary<string, object> userData = new Dictionary<string, object>
        {
            {"NICKNAME",nickName },
            {"CREATED_AT", FieldValue.ServerTimestamp }
        };

        userRef.SetAsync(userData).ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                Debug.Log($"´Ð³×ÀÓ ¼³Á¤ ¿Ï·á : {nickName}");
                NickName = nickName;
                SceneManager.LoadScene("Main");
            }
            else
            {
                Debug.LogError("´Ð³×ÀÓ ¼³Á¤ ½ÇÆÐ");
                
            }
        });
    }
}  // ¸ÞÀÎÀÇ ³¡
