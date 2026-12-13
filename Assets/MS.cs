using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;

public class MS : MonoBehaviour
{
    public int shirina;
    public float tree_int, people_int, base_temperature, cd, temperature_speed, walls_temperature_speed;
    public GameObject tree, people, stena, termtexgo;
    public List<GameObject> objects = new List<GameObject>();
    public GameObject[,] cell;
    public GameObject[,,] walls;
    public float[,] temperature;
    public bool termmode;
    public TileBase snow;
    public Tilemap Tilemap;

    public GameObject find_nearest_object(Vector2 position, float radius, LayerMask layer, System.Func<GameObject, bool> filter = null)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(position, radius, layer);
        GameObject nearest_object = null;
        float shortest_distance = float.MaxValue;
        foreach (var hit in hits)
        {
            if (filter != null && !filter(hit.gameObject)) continue;
            //float distance = (_object.transform.position - this_gameObject.transform.position).sqrMagnitude;
            float distance = Vector2.Distance(position, hit.transform.position);
            if (distance < shortest_distance)
            {
                shortest_distance = distance;
                nearest_object = hit.gameObject;
            }
        }
        return nearest_object;
    }

    void Start()
    {
        cell = new GameObject[shirina, shirina];
        temperature = new float[shirina, shirina];
        walls = new GameObject[shirina, shirina, 2];
        transform.position = -Vector2.one * shirina / 2;
        for (int x = 0; x < shirina; x++) for (int y = 0; y < shirina; y++)
        {
            Tilemap.SetTile(new Vector3Int(x, y), snow);
            temperature[x, y] = base_temperature;
            if (Random.value > tree_int) cell[x, y] = Instantiate(tree, new Vector2(x + 0.5f, y + 0.5f), Quaternion.identity);
            if (Random.value > people_int) Instantiate(people, new Vector2(x + 0.5f, y + 0.5f), Quaternion.identity);

        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            termmode = !termmode;
            termtexgo.SetActive(termmode);
            for (int x = 0; x < shirina; x++) for (int y = 0; y < shirina; y++)
            {
                walls[x, y, 0].GetComponent<SpriteRenderer>().color = termmode ? Color.Lerp(Color.blue, Color.yellow, Mathf.InverseLerp(-30, 30, walls[x, y, 0].GetComponent<Obj>().temperature)) : new Color(0.25f, 0.15f, 0);
                walls[x, y, 1].GetComponent<SpriteRenderer>().color = termmode ? Color.Lerp(Color.blue, Color.yellow, Mathf.InverseLerp(-30, 30, walls[x, y, 1].GetComponent<Obj>().temperature)) : new Color(0.25f, 0.15f, 0);
            }
        }
        cd -= Time.deltaTime;
        if (cd < 0)
        {
            float[,] new_temperature = new float[shirina, shirina];
            float[,,] new_walls_temperature = new float[shirina, shirina, 2];
            Texture2D temptex = new Texture2D(shirina, shirina);
            for (int x = 0; x < shirina; x++) for (int y = 0; y < shirina; y++)
            {
                new_temperature[x, y] += y + 1 < shirina ? (walls[x, y, 1] == null ? temperature[x, y + 1] : Mathf.Lerp(temperature[x, y], walls[x, y, 1].GetComponent<Obj>().temperature, walls_temperature_speed)) : base_temperature;
                new_temperature[x, y] += x + 1 < shirina ? (walls[x, y, 0] == null ? temperature[x + 1, y] : Mathf.Lerp(temperature[x, y], walls[x, y, 0].GetComponent<Obj>().temperature, walls_temperature_speed)) : base_temperature;
                new_temperature[x, y] += y - 1 >= 0 ? (walls[x, y - 1, 1] == null ? temperature[x, y - 1] : Mathf.Lerp(temperature[x, y], walls[x, y - 1, 1].GetComponent<Obj>().temperature, walls_temperature_speed)) : base_temperature;
                new_temperature[x, y] += x - 1 >= 0 ? (walls[x - 1, y, 0] == null ? temperature[x - 1, y] : Mathf.Lerp(temperature[x, y], walls[x - 1, y, 0].GetComponent<Obj>().temperature, walls_temperature_speed)) : base_temperature;
                new_temperature[x, y] /= 4;

                if (x + 1 < shirina && walls[x, y, 0] != null) new_walls_temperature[x, y, 0] = Mathf.Lerp(walls[x, y, 0].GetComponent<Obj>().temperature, (temperature[x, y] + temperature[x + 1, y]) / 2, temperature_speed * walls_temperature_speed);
                if (y + 1 < shirina && walls[x, y, 1] != null) new_walls_temperature[x, y, 1] = Mathf.Lerp(walls[x, y, 1].GetComponent<Obj>().temperature, (temperature[x, y] + temperature[x, y + 1]) / 2, temperature_speed * walls_temperature_speed);

                temptex.SetPixel(x, y, Color.Lerp(Color.blue, Color.yellow, Mathf.InverseLerp(-30, 30, new_temperature[x, y])));
            } 
            temperature = new_temperature;
            for (int x = 0; x < shirina; x++) for (int y = 0; y < shirina; y++)
            {
                if (walls[x, y, 0] != null) walls[x, y, 0].GetComponent<Obj>().temperature = new_walls_temperature[x, y, 0];
                if (walls[x, y, 1] != null) walls[x, y, 1].GetComponent<Obj>().temperature = new_walls_temperature[x, y, 1];
            }
            temptex.Apply();
            termtexgo.GetComponent<SpriteRenderer>().sprite = Sprite.Create(temptex, new Rect(0, 0, shirina, shirina), new Vector2(0.5f, 0.5f), 1);
        }
    }
}
