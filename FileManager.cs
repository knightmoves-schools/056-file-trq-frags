namespace knightmoves;

public class FileManager{

    public void Create(string fileName){
        if(!File.Exists(fileName)){
            File.Create(fileName).Close();
        }
    }
}