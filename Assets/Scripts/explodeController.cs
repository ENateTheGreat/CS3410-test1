/* Author: E. Nathan Lee 
 * Date: 11/9/2025
 * Description: Handles the explosion animation memory cleanup
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class explodeController : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject, 1.75f); // Another cleanup to save memory
    }
}
