using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Chat : MonoBehaviour
{
    public TextMeshPro text;
    public float thoiGianHienThi = 5f;
    private Coroutine c;
    private void Start()
    {
        text.text = string.Empty;
        c = null;
    }
    public void ShowChat(string nd)
    {
        text.text = nd;
        if (c != null) StopCoroutine(c);
        StartCoroutine(IEtatChat());
    }
    IEnumerator IEtatChat()
    {
        yield return new WaitForSeconds(thoiGianHienThi);
        text.text = string.Empty;
    }
}
