namespace GremioDeIpu.Application.ViewModels;

public class ResultViewModel<T>
{
    public ResultViewModel(T data)
    {
        Data = data;
    }

    public ResultViewModel(T data, List<string>? errors)
    {
        Data = data;
        
        if(errors is {Count: > 0}) Errors = errors;
    }

    public ResultViewModel(string error)
    {
        Errors.Add(error);
    }

    public T? Data { get; private set; }
    public List<string> Errors { get; private set; } = [];
    public bool Success => Errors.Count == 0;
}